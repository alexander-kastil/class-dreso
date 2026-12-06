# Ein Softwareprojekt mit dem GitHub MCP Server verwalten

**Requirements & Setup:** [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [Permissions](../../../setup/permissions.md)

[Lab 01](../06-own-mcp-server/lab-01-give-an-agent-mcp-tools-standard-de.md) nutzte einen Server, den der Kurs selbst hostet, ohne Authentication; alle Teilnehmer riefen dieselben Tools mit denselben Rechten auf. Dieses Lab ist die Alternative für Tenants, die den eigenen HR Server nicht wollen. Sie bauen einen Agent namens GitHub Project Buddy auf dem Remote GitHub MCP Server, dem Vendor-Server, den GitHub für alle betreibt.

Die Lektion ist, als wer der Agent handelt. Jeder Aufruf läuft als der GitHub User, der sich angemeldet hat, die Berechtigungen kommen also von GitHub und nicht vom Agent: Wer keinen Schreibzugriff auf das Repository hat, dessen Agent hat ihn auch nicht. Außerdem entscheidet der Server, welche Tools es gibt, über Toolsets, die GitHub ein- oder ausschaltet.

Sie arbeiten an einer Beispiel-App für die Raumbuchung, die in einem GitHub Repository geplant ist: drei Epics mit Sub-Issues, ein Bug, eine Doku-Aufgabe und eine CI-Aufgabe. Am Ende liest der Agent Issues, legt sie an, kommentiert und schließt sie.

![Der Copilot Studio Agent GitHub Project Buddy ruft den GitHub MCP Server über eine Connection auf, die mit Ihrem eigenen GitHub Account angemeldet ist; der Server liest und schreibt dann als dieser User die Issues des Repositorys.](_images/github-mcp-per-user-connection.svg)

**Geschätzte Dauer:** etwa 45 Minuten

## Was Sie lernen

- Wie sich ein Vendor MCP Server vom HR Server des Kurses unterscheidet: OAuth-Anmeldung pro User und Tools, die von Toolsets abhängen
- Wie Sie den GitHub MCP Server in Copilot Studio als Tool registrieren und mit Ihrem eigenen GitHub Account verbinden
- Wie ein Agent vor jeder Änderung um Bestätigung bittet
- Wie Sie mit Prompts in natürlicher Sprache Issues lesen und ändern

## Die beteiligten Teile

```mermaid
flowchart LR
    A["Copilot Studio<br/>GitHub Project Buddy"] --> B["MCP tool<br/>registration"]
    B --> C["Your connection<br/>signed in to GitHub"]
    C --> D["GitHub MCP Server<br/>api.githubcopilot.com/mcp"]
    D --> E["Repository<br/>alexander-kastil/copilot-at-work<br/>(issues)"]
```

Die Registrierung wird einmal in Ihrer Environment definiert. Die Connection enthält Ihre GitHub-Anmeldung, deshalb sieht der Server Ihren User und kein gemeinsames Servicekonto. Ein zweiter Teilnehmer mit einem anderen GitHub Account bekommt eine andere Connection und andere Berechtigungen auf demselben Repository.

## Das Beispielprojekt

Das Repository [alexander-kastil/copilot-at-work](https://github.com/alexander-kastil/class-dreso) ist bereits mit den Issues #1 bis #14 aus [project-seed.json](github-mcp/project-seed.json) befüllt.

| Issue | Titel | Hinweise |
| --- | --- | --- |
| #1 | Epic: Sign-in and user profile | Sprint 1; Sub-Issues #2 und #3 |
| #4 | Epic: Find and book a room | Sprint 2; Sub-Issues #5, #6, #7 und #8 |
| #9 | Epic: Notifications and calendar | Sprint 3; Sub-Issues #10 und #11 |
| #12 | Bug: Room search ignores the user's time zone | Labels `bug`, `backend`; Sprint 1 |
| #13 | Write README with local setup steps | Label `documentation`; Sprint 1 |
| #14 | Set up CI build and tests with GitHub Actions | Label `devops`; Sprint 1 |

Die Labels sind `epic`, `feature`, `bug`, `documentation`, `devops`, `frontend` und `backend`. Die Milestones sind Sprint 1, Sprint 2 und Sprint 3.

Um ein anderes Repository zu verwenden, führen Sie `setup-project.sh` aus dem Ordner [github-mcp](github-mcp/requirements.md) dagegen aus und ersetzen Sie `alexander-kastil/copilot-at-work` in den Instructions von Übung 1; die Issue-Nummern stimmen, wenn das Repository vor dem Skript leer ist.

## Die verfügbaren Tools

Der GitHub MCP Server bietet weit mehr Tools als die sechs aus Lab 01. Dieses Lab nutzt diese:

| Tool | Toolset | Was es tut |
| --- | --- | --- |
| `list_issues` | `issues` | Listet die Issues eines Repositorys, filterbar nach State, Labels und mehr |
| `search_issues` | `issues` | Durchsucht Issues mit einer Query |
| `issue_read` | `issues` | Liest ein Issue; über seinen `method` liefert es auch Kommentare, Sub-Issues, das Parent Issue und Labels |
| `issue_write` | `issues` | Erstellt oder aktualisiert ein Issue, einschließlich State, Labels, Milestone und Parent |
| `sub_issue_write` | `issues` | Fügt Sub-Issues hinzu, entfernt sie oder ordnet sie neu |
| `add_issue_comment` | `issues` | Fügt einem Issue einen Kommentar hinzu |

## Voraussetzungen

- Ein GitHub Account mit Schreibzugriff auf das Repository. Die vollständige Liste dessen, was Teilnehmer, der Tenant und die Person, die das Skript ausführt, brauchen, steht in [requirements.md](github-mcp/requirements.md).
- Ein Microsoft 365 Tenant und Ihre eigene Power Platform Environment mit Copilot Studio: Wählen Sie unten in der linken Navigation den Namen der Environment (**Switch environment**) und prüfen Sie, dass unter **Current environment** die nach Ihrem Account benannte Environment steht. Arbeiten Sie das ganze Lab darin, nie in der gemeinsamen Default Environment.
- Eine Data Policy, die die Connection erlaubt: Copilot Studio erreicht MCP Server über Power Platform Connectors, eine Data Policy, die den Connector blockiert, blockiert deshalb auch den Server und seine Tools.
- Für den Agent eingeschaltete Generative Orchestration, weil Copilot Studio MCP Tools nur damit nutzt.

> **Warnung:** Alle im Kurs arbeiten im selben Repository. Setzen Sie Ihren eigenen Namen in den Titel jedes Issues, das Sie anlegen, und rechnen Sie mit Issues anderer Teilnehmer.

---

## Übung 1: Den Agent erstellen

### Schritt 1: Den Agent anlegen

Öffnen Sie [Copilot Studio](https://copilotstudio.microsoft.com) und wechseln Sie zu Ihrer eigenen Environment. Wählen Sie auf der Startseite unter **Explore what else is possible with agents** den Eintrag **Agent** mit dem Badge **Standard**. Der Dialog **Name your agent** fragt nur nach dem Namen; geben Sie ihn ein und bestätigen Sie.

- **Name:**

```text
GitHub Project Buddy
```

> **Hinweis:** Nach der Bestätigung des Namens zeigt der Agent etwa 40 Sekunden lang "Setting up...", bevor **Edit** funktioniert. Erscheint zuvor ein Banner "Can't check the license", wählen Sie **Try again**.

Wählen Sie dann auf der Seite **Overview** jeweils **Edit** in **Details** und **Instructions**, tragen Sie die folgenden Werte ein und wählen Sie jeweils **Save**:

- **Description:**

```text
An assistant that reads and manages the issues of a GitHub
repository through the GitHub MCP server
```

- **Instructions:**

```text
You are a project assistant for a software team. You work on the GitHub repository
alexander-kastil/copilot-at-work, a room booking app.
Always name the issue numbers, for example #5, whenever you mention an issue, and keep the answers short.
Before you create, change or close anything, tell the user exactly what you are about to do and wait for
a clear yes. Never change an issue that the user did not ask about.
When you list issues, show the number, the title, the state and the labels.
```

Wählen Sie **Publish**.

Die Bestätigungsregel gehört in die Instructions, weil der Server nicht nachfragt: GitHub führt aus, was der angemeldete User darf. Beachten Sie, dass die Instructions keine Tool-Namen enthalten; die Orchestration gleicht Ihre Anfrage mit den Tool-Beschreibungen ab, die der Server veröffentlicht.

Die Generative Orchestration ist bei einem neuen Agent bereits an. Zum Prüfen öffnen Sie **Settings > Generative AI > Orchestration**: Bei der Frage "Use generative AI orchestration for your agent's responses?" ist **Yes - Responses will be dynamic, using available tools and knowledge as appropriate** vorausgewählt.

---

## Übung 2: Den GitHub MCP Server als Tool hinzufügen und verbinden

### Schritt 1: Den vorgefertigten Server finden

Öffnen Sie in Ihrem Agent das Überlaufmenü in der Kopfzeile des Agents (es zeigt **+7**), wählen Sie **Tools** und dann **Add a tool**. Wählen Sie den Tab **Model Context Protocol**, geben Sie `GitHub` in das Suchfeld ein und drücken Sie die Eingabetaste.

Wählen Sie **Github MCP Server** (Publisher GitHub). Das ist ein vorgefertigter Eintrag: Sie brauchen weder eine Server URL noch eine Client ID noch ein Client Secret, und die Anmeldung im nächsten Schritt ist die ganze Einrichtung.

### Schritt 2: Mit Ihrem GitHub Account verbinden

**Connection** zeigt **Not connected**. Wählen Sie **Create new connection**; der Dialog **Connect to GitHub** öffnet sich mit einem optionalen **Display name**. Wählen Sie **Create**: Ein GitHub-Anmeldefenster öffnet sich. Melden Sie sich mit Ihrem eigenen GitHub Account an und autorisieren Sie den Zugriff.

Im Dialog **Add tool** ist die Schaltfläche **Add** in der Fußzeile grau, bis die Connection verbunden ist. Wählen Sie **Add**: Das Tool erscheint in Ihrer Liste **Tools** als "Github MCP Server".

Das ist der Schritt, um den es in diesem Lab geht: Die Connection trägt Ihre GitHub-Identität, deshalb darf der Agent ab jetzt genau das, was Ihr Account darf.

### Schritt 3: Die Tools mit Lab 01 vergleichen

Wählen Sie das neue Tool in der Liste **Tools**, um seine Detailseite zu öffnen. Der Abschnitt **Tools** listet die Tools des Servers mit Namen und Beschreibungen.

Vergleichen Sie das mit Lab 01. Der HR Server listete sechs Tools, alle für einen einzigen Zweck geschrieben. Der GitHub Server listet viele Tools für Repositories, Issues, Pull Requests und User, und Sie können die ausschalten, die Sie nicht möchten: Schalten Sie **Allow all** aus, um einen Schalter pro Tool zu erhalten, wählen Sie **Save** und wählen Sie **Publish**.

Suchen Sie die Tools der Tabelle oben. Die Detailseite listet 50 Tools, alle eingeschaltet unter **Allow all**. `list_issues`, `issue_read`, `issue_write`, `sub_issue_write` und `add_issue_comment` stehen in der Liste. Ist die Liste leer oder unvollständig, laden Sie die Seite neu.

> TODO: Einen Screenshot der Tool-Liste ergänzen. Der aufgenommene zeigt das Profilbild des angemeldeten Users, nehmen Sie also einen neuen mit einem neutralen Profil auf.


---

## Übung 3: Das Projekt lesen

Wählen Sie **Publish** und nutzen Sie dann das Test Panel. Der Agent bittet Sie, sich zu verbinden, falls die Connection noch nicht bereit ist; wählen Sie **Open connection manager**, verbinden Sie sich dort und wählen Sie **Retry**.

> **Hinweis:** Die ersten Antworten dauern etwa 30 Sekunden, weil der Agent zuerst das Tool aufruft und dann die Antwort schreibt.

Der erste Prompt liest mit `list_issues`:

```text
List the open issues of the milestone Sprint 1.
```

Erwartet: Der Agent nennt die Issues #1, #2, #3, #5, #12, #13 und #14 mit ihren Titeln. Hat ein Kursteilnehmer eines davon geändert, weicht die Liste ab.

Folgen Sie nun einem Epic bis zu seinen Sub-Issues:

```text
Show the sub-issues of epic #4 with their state.
```

Erwartet: #5 Room search by date, time and capacity, #6 Room list with filters, #7 Book a room and prevent double bookings und #8 Cancel or change a booking, jeweils mit ihrem State. Der Agent nutzt dafür `issue_read`.

```text
Which open issues are bugs?
```

Erwartet: #12, der Zeitzonen-Bug in der Raumsuche.

```text
Summarize what is still open for the epic "Find and book a room".
```

Erwartet: eine kurze Zusammenfassung, die #4 und seine vier Sub-Issues nennt und sie nach den Milestones Sprint 1 und Sprint 2 gruppiert.

---

## Übung 4: Issues ändern, mit Bestätigung

Jeder Schreibzugriff in dieser Übung läuft als Sie, deshalb braucht der Agent zuerst Ihre Bestätigung. Ersetzen Sie `<your name>` in den Prompts durch Ihren eigenen Namen.

### Schritt 1: Ein Feature Issue unter Epic #4 anlegen

```text
Create a feature issue titled "<your name>: Show room photos in the room list" with the labels
feature and frontend and the milestone Sprint 2, as a sub-issue of epic #4.
```

Erwartet: Der Agent wiederholt zuerst, was er anlegen will, und bittet um Bestätigung. Antworten Sie `yes`. Danach legt er das Issue mit `issue_write` an und gibt Nummer und Link zurück; öffnen Sie es auf GitHub und prüfen Sie Labels, Milestone und Parent.

> **Tipp:** Fehlt der Parent-Link, bitten Sie den Agent, "add the new issue as a sub-issue of #4"; das nutzt `sub_issue_write`.

### Schritt 2: Ein Issue kommentieren

```text
Add a comment to issue #5: "<your name>: Please also return the room's equipment in the search result."
```

Erwartet: Der Agent bittet um Bestätigung und postet den Kommentar dann mit `add_issue_comment`. Der Kommentar erscheint auf GitHub unter #5 mit Ihrem GitHub User Namen als Autor, nicht mit dem des Agents.

### Schritt 3: Ein Issue schließen

```text
Close issue #13 as completed.
```

Erwartet: Der Agent bittet um Bestätigung und schließt #13 dann mit `issue_write` und dem State Reason `completed`. Die README-Aufgabe ist jetzt auf GitHub geschlossen.

> **Hinweis:** #13 wird für den ganzen Kurs nur einmal geschlossen. Hat ein Kursteilnehmer es vor Ihnen geschlossen, sagt Ihnen der Agent, dass es schon geschlossen ist; bitten Sie ihn, das Issue zuerst wieder zu öffnen, oder nutzen Sie ein anderes Issue, das Ihr Trainer nennt.

---

## Übung 5: In Microsoft 365 Copilot veröffentlichen

Wählen Sie **Channels** (im Überlaufmenü **+7**) und dann die Karte **Microsoft 365 and Microsoft Teams**. **Make agent available in Microsoft 365 Copilot** ist bereits angehakt; ist es das nicht, setzen Sie das Häkchen.

Wählen Sie **Add channel**: Die Meldung "The channel was added" erscheint. **Save** bleibt grau, wenn sich nichts geändert hat. Wählen Sie erneut **Publish**.

Wählen Sie dann **See agent in Microsoft 365**. Eine kurze Seite "Trying to sign you in" braucht keine Eingabe und öffnet die Agent-Seite "GitHub Project Buddy" in Microsoft 365 Copilot. Wählen Sie **Add**: Der Chat mit dem Agent öffnet sich, mit dem Feld "Message Copilot".

> **Hinweis:** Direkt nach dem Veröffentlichen kann der Link statt auf dem Agent auf der Startseite von Microsoft 365 Copilot landen. Warten Sie einige Minuten und wählen Sie **See agent in Microsoft 365** erneut.

Senden Sie diesen Prompt:

```text
List the open issues of the milestone Sprint 1.
```

Sie werden erneut aufgefordert, sich zu verbinden. Das ist so gewollt: Eine Connection gehört zu einem Kontext, und Microsoft 365 Copilot ist ein anderer als das Maker Portal. Diesmal können Sie die Connection aus Übung 2 wiederverwenden, eine neue GitHub-Anmeldung ist also nicht nötig.

1. Der Agent antwortet "Let's get you connected first" mit den Schaltflächen **Open connection manager**, **Retry** und **Cancel**. Wählen Sie **Open connection manager**; die Seite **Manage your connections** öffnet sich in einem neuen Tab.
1. Die Zeile GitHub zeigt "Used By 1 tool" und den Status **Not Connected**. Wählen Sie **Connect**.
1. Der Dialog **Create or pick a connection** listet Ihre Connection GitHubMCP aus Übung 2 bereits auf. Wählen Sie **Submit**.
1. Die Zeile zeigt jetzt **Connected**. Wählen Sie unten auf der Seite **Submit**.
1. Kehren Sie zum Chat zurück und wählen Sie **Retry** in der Antwort des Agents. Der Chat kann zwei identische Connect-Karten zeigen, eine pro Versuch.

![Der Dialog Create or pick a connection im Connection Manager listet die Connection GitHubMCP aus Übung 2 mit einem grünen Haken auf und bietet die Schaltflächen Submit und Cancel.](_images/m365-copilot-github-connection.png)

Erwartet: Der Agent listet #1, #2, #3, #5, #12, #13 und #14, jeweils als Link auf das Issue, dieselben Issues wie in Übung 3.

---

## Checkpoint

- [ ] Das Tool `GitHub MCP Server` ist im Agent mit einer Connection registriert, die Ihren eigenen GitHub Account nutzt
- [ ] Der Agent listet die offenen Issues von Sprint 1 und die Sub-Issues von Epic #4
- [ ] Der Agent bittet um Bestätigung, bevor er ein Issue anlegt, kommentiert und #13 schließt
- [ ] Ihr Feature Issue existiert unter Epic #4 mit seinen Labels und seinem Milestone
- [ ] Der Agent antwortet in Microsoft 365 Copilot, nachdem Sie sich dort verbunden haben

## Troubleshooting

| Symptom | Ursache |
| --- | --- |
| Das GitHub-Anmeldefenster öffnet sich nicht oder endet mit einem Fehler | Der Browser blockiert das Popup; erlauben Sie Popups für Copilot Studio und wählen Sie erneut **Create** |
| Ein Schreibzugriff liefert 403 oder "Resource not accessible" | Ihr GitHub Account hat keinen Schreibzugriff auf das Repository; bitten Sie den Eigentümer, Sie als Collaborator hinzuzufügen |
| Der Agent legt ein Issue an oder schließt es, ohne zu fragen | In den Instructions fehlt die Bestätigungsregel; ergänzen Sie sie in Übung 1 und veröffentlichen Sie erneut |
| See agent in Microsoft 365 öffnet die Startseite von Copilot, nicht den Agent | Der Agent ist dort noch nicht verfügbar; warten Sie nach dem Veröffentlichen einige Minuten und wählen Sie den Link erneut |
| In Microsoft 365 Copilot findet der Agent die offenen Issues, kann aber nicht sagen, welche zu einem Milestone gehören | Fragen Sie wie in Übung 3, zum Beispiel "List the open issues of the milestone Sprint 1." |
| Der Agent ruft nie ein Tool auf | Der Agent wurde nach dem Hinzufügen des Tools nicht veröffentlicht, die Generative Orchestration ist aus, oder die Connection fehlt |
| Die Issue-Liste weicht von diesem Lab ab | Andere Teilnehmer arbeiten im selben Repository; lesen Sie die Nummern aus der Antwort des Agents, nicht aus diesem Text |

## Zurücksetzen nach dem Kurs

Führen Sie `setup-project.sh` erneut aus, legt es fehlende Beispiel-Issues wieder an und verwendet Vorhandenes weiter. Es löscht die Issues nicht, die Teilnehmer angelegt haben, und es öffnet #13 nicht wieder. Schließen oder löschen Sie die Issues der Teilnehmer und öffnen Sie #13 von Hand wieder.

## Referenz

- [GitHub MCP server repository](https://github.com/github/github-mcp-server) (Tools und Toolsets)
- [Remote GitHub MCP server](https://github.com/github/github-mcp-server/blob/main/docs/remote-server.md) (URL, Toolset-Header und URL-Pfade)
- [Connect your agent to an existing MCP server](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-existing-server-to-agent)
- [Add tools and resources from an MCP server to your agent](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-components-to-agent)
- [Extend your agent with Model Context Protocol](https://learn.microsoft.com/microsoft-copilot-studio/agent-extend-action-mcp)
- [GitHub MCP sample project: requirements](github-mcp/requirements.md)
