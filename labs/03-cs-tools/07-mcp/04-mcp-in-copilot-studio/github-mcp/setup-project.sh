#!/usr/bin/env bash
# Creates the repository, labels, milestones, issues, sub-issues and project board
# described in project-seed.json. Safe to run again: existing items are reused.
# Requires: gh (signed in, with project scope: gh auth refresh -s project) and jq.
# Usage: ./setup-project.sh project-seed.json
set -euo pipefail

SEED="${1:-project-seed.json}"
seed() { jq -r "$@" "$SEED"; }

OWNER=$(seed '.owner')
REPO_NAME=$(seed '.repo.name')
REPO="$OWNER/$REPO_NAME"
MAP=$(mktemp)                      # key <tab> issue number <tab> issue url
trap 'rm -f "$MAP"' EXIT
lookup() { awk -F'\t' -v k="$1" -v c="$2" '$1 == k { print $c }' "$MAP"; }

echo "Repository $REPO"
if ! gh api "repos/$REPO" >/dev/null 2>&1; then
  gh repo create "$REPO" "--$(seed '.repo.visibility')" \
    --description "$(seed '.repo.description')" --add-readme >/dev/null
  echo "  created"
fi

echo "Collaborators"
while IFS=$'\t' read -r user perm <&3; do
  gh api -X PUT "repos/$REPO/collaborators/$user" -f permission="$perm" >/dev/null
  echo "  invited $user ($perm)"
done 3< <(seed '.collaborators[]? | [.username, (.permission // "push")] | @tsv')

echo "Labels"
existing_labels=$(gh api "repos/$REPO/labels?per_page=100" --paginate --jq '.[].name')
while IFS=$'\t' read -r name color desc <&3; do
  if ! grep -Fxq "$name" <<<"$existing_labels"; then
    gh api "repos/$REPO/labels" -f name="$name" -f color="$color" -f description="$desc" >/dev/null
    echo "  created $name"
  fi
done 3< <(seed '.labels[] | [.name, .color, .description] | @tsv')

echo "Milestones"
existing_ms=$(gh api "repos/$REPO/milestones?state=all&per_page=100" --jq '.[].title')
while IFS=$'\t' read -r title due desc <&3; do
  if ! grep -Fxq "$title" <<<"$existing_ms"; then
    gh api "repos/$REPO/milestones" -f title="$title" -f description="$desc" \
      -f due_on="${due}T12:00:00Z" >/dev/null
    echo "  created $title"
  fi
done 3< <(seed '.milestones[] | [.title, .due_on, .description] | @tsv')

echo "Issues"
milestones=$(gh api "repos/$REPO/milestones?state=all&per_page=100" --jq 'map({(.title): .number}) | add // {}')
existing_issues=$(gh api "repos/$REPO/issues?state=all&per_page=100" --paginate \
  --jq '.[] | select(.pull_request | not) | {title, url: .html_url}' | jq -s '.')
while read -r issue <&3; do
  key=$(jq -r '.key' <<<"$issue")
  title=$(jq -r '.title' <<<"$issue")
  url=$(jq -r --arg t "$title" '[.[] | select(.title == $t)][0].url // empty' <<<"$existing_issues")
  if [ -z "$url" ]; then
    url=$(jq -c --argjson ms "$milestones" \
      '{title, body: (.body // ""), labels: (.labels // []), assignees: (.assignees // [])}
       + (if .milestone then {milestone: $ms[.milestone]} else {} end)' <<<"$issue" |
      gh api "repos/$REPO/issues" --input - --jq '.html_url')
    echo "  created #${url##*/} $title"
  fi
  printf '%s\t%s\t%s\n' "$key" "${url##*/}" "$url" >>"$MAP"
done 3< <(seed -c '.issues[]')

echo "Sub-issues"
while IFS=$'\t' read -r key parent <&3; do
  child_no=$(lookup "$key" 2)
  parent_no=$(lookup "$parent" 2)
  subs=$(gh api "repos/$REPO/issues/$parent_no/sub_issues?per_page=100" --jq '.[].number')
  if ! grep -Fxq "$child_no" <<<"$subs"; then
    child_id=$(gh api "repos/$REPO/issues/$child_no" --jq '.id')
    gh api "repos/$REPO/issues/$parent_no/sub_issues" -F sub_issue_id="$child_id" >/dev/null
    echo "  #$child_no under #$parent_no"
  fi
done 3< <(seed '.issues[] | select(.parent) | [.key, .parent] | @tsv')

echo "Project board"
title=$(seed '.project.title')
project=$(gh project list --owner "$OWNER" --limit 100 --format json |
  jq -c --arg t "$title" '[.projects[] | select(.title == $t)][0] // empty')
if [ -z "$project" ]; then
  project=$(gh project create --owner "$OWNER" --title "$title" --format json)
  echo "  created $title"
fi
PROJECT_NO=$(jq -r '.number' <<<"$project")
PROJECT_ID=$(jq -r '.id' <<<"$project")
gh project link "$PROJECT_NO" --owner "$OWNER" --repo "$REPO_NAME" >/dev/null 2>&1 ||
  echo "  link to repository skipped (already linked or not allowed)"

fields_json() { gh project field-list "$PROJECT_NO" --owner "$OWNER" --limit 100 --format json; }
fields=$(fields_json)
while read -r f <&3; do
  name=$(jq -r '.name' <<<"$f")
  type=$(jq -r '.type' <<<"$f")
  if ! jq -e --arg n "$name" '.fields[] | select(.name == $n)' <<<"$fields" >/dev/null; then
    args=(project field-create "$PROJECT_NO" --owner "$OWNER" --name "$name" --data-type "$type")
    if [ "$type" = SINGLE_SELECT ]; then
      args+=(--single-select-options "$(jq -r '.options | join(",")' <<<"$f")")
    fi
    gh "${args[@]}" >/dev/null
    echo "  field $name"
  fi
done 3< <(seed -c '.project.fields[]')
fields=$(fields_json)

echo "Project items"
items=$(gh project item-list "$PROJECT_NO" --owner "$OWNER" --limit 1000 --format json)
while read -r issue <&3; do
  key=$(jq -r '.key' <<<"$issue")
  url=$(lookup "$key" 3)
  item_id=$(jq -r --arg u "$url" '[.items[] | select(.content.url == $u)][0].id // empty' <<<"$items")
  if [ -z "$item_id" ]; then
    item_id=$(gh project item-add "$PROJECT_NO" --owner "$OWNER" --url "$url" --format json --jq '.id')
  fi
  while IFS=$'\t' read -r fname fvalue <&4; do
    field=$(jq -c --arg n "$fname" '.fields[] | select(.name == $n)' <<<"$fields")
    if [ -z "$field" ]; then echo "  warning: no field '$fname'" >&2; continue; fi
    args=(project item-edit --id "$item_id" --project-id "$PROJECT_ID" --field-id "$(jq -r '.id' <<<"$field")")
    if [ "$(jq -r '.type' <<<"$field")" = ProjectV2SingleSelectField ]; then
      opt=$(jq -r --arg v "$fvalue" '.options[] | select(.name == $v) | .id' <<<"$field")
      if [ -z "$opt" ]; then echo "  warning: no option '$fvalue' in '$fname'" >&2; continue; fi
      args+=(--single-select-option-id "$opt")
    else
      case "$(seed --arg n "$fname" '.project.fields[] | select(.name == $n) | .type')" in
        NUMBER) args+=(--number "$fvalue") ;;
        DATE)   args+=(--date "$fvalue") ;;
        *)      args+=(--text "$fvalue") ;;
      esac
    fi
    gh "${args[@]}" >/dev/null
  done 4< <(jq -r '.fields // {} | to_entries[] | [.key, (.value | tostring)] | @tsv' <<<"$issue")
  echo "  #$(lookup "$key" 2) on the board"
done 3< <(seed -c '.issues[]')

echo "Done: $(jq -r '.url' <<<"$project")"
