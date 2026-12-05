---
slide: "03-02"
topic: 03-custom-skills
title: "SKILL.md frontmatter"
subtitle: "Two required fields: name and description"
layout: diagram
media-source: existing
media-file: demos/06-cowork/pptx/images/03-02-the-skill-md-frontmatter.png
order: 15
source: demos/06-cowork/03-custom-skills/readme.md
---

# SKILL.md frontmatter

## Content

- **name** and **description** are required in every SKILL.md
- **name**: kebab-case, up to 64 characters, same as the folder
- **description**: up to 1,024 characters, with trigger phrases

## Speaker Notes

The frontmatter is the YAML block between the two --- lines at the top of a SKILL.md. The diagram shows an example skill called weekly-report.

Required: every SKILL.md needs name and description. A skill file you upload must include both, and a plugin package fails validation with an error for each one that is missing.

Name: lowercase letters, numbers and single hyphens, up to 64 characters, and exactly the folder name. weekly-report/ carries name: weekly-report; Weekly_Report or a folder called my-skill fails.

Description: up to 1,024 characters that say what the skill does and when to use it. Put the phrases people actually type into it, because this line is what Cowork matches a task against.
