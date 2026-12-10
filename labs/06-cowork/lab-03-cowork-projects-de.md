# Lab 03: Arbeit mit Cowork Projects organisieren

**Requirements & Setup:** [Cowork access](../../setup/07-cowork-tenant-setup.md)

> **Vorschlag: Führen Sie dieses Lab mit einem günstigeren Model aus.** Wählen Sie im Model Picker von Cowork (**Model and generation settings**) **Sonnet 5.5** ("Efficient for everyday tasks") statt **Auto**, und ziehen Sie den Regler **Effort level** auf **Light**, seine Stufe ganz links, statt **Medium (default)**. Hat Ihr Tenant die Anthropic Models abgeschaltet, wählen Sie stattdessen **GPT 5.5**.

In diesem Lab führen Sie eine Arbeit, die sich über mehrere Cowork Tasks erstreckt, als ein Project. Sie leiten den Betrieb bei Grey Logistics, und der neue Vienna Hub öffnet am 07 Dec 2026. Jedes Status Briefing und jedes Entscheidungsmemo zum Launch geht an denselben Vorstand, verwendet dieselben Begriffe und folgt demselben einseitigen Format: Das legen Sie einmal im Project fest, statt es in jedem Prompt zu wiederholen.

Das Lab steht für sich: Sie brauchen ein Konto mit Cowork und die drei Dateien im Ordner [lab-03-cowork-projects](lab-03-cowork-projects), nichts aus den anderen Labs.

![Ein Project Q3 Close enthält seine Instructions, die Tasks unter Recent, die Dateien unter Outputs und den Project context; ein neuer Task, der auf der Seite des Projects startet, übernimmt die Instructions und den verfügbaren Kontext, und seine Datei landet unter Outputs.](../../demos/06-cowork/pptx/images/04-01-what-a-project-holds.svg)

Am Ende dieses Labs können Sie:

- Ein Project anlegen und ihm eine Regeldatei geben, der jeder Task darin folgt
- Tasks auf der Seite des Projects starten und ihre Dateien unter **Outputs** finden
- Einen bestehenden Chat ins Project holen und einen Task wieder herausnehmen
- Sehen, dass die Regeln des Projects an seiner Grenze aufhören
- Das Project umbenennen, archivieren und wiederherstellen

## Voraussetzungen

- Ein Microsoft 365 Konto mit einer Microsoft 365 Copilot Lizenz und Zugang zu Cowork (eine Spending Policy für Copilot Credits, die **Cowork** auswählt, deckt Sie ab)
- Die Lab-Dateien, auf Ihren Computer heruntergeladen:

| Datei | Inhalt |
| --- | --- |
| [vienna-hub-launch-plan.xlsx](lab-03-cowork-projects/vienna-hub-launch-plan.xlsx) | Blatt **Milestones**: sieben Meilensteine des Launches mit Owner, Fälligkeit, Status und Notizen. Blatt **Budget**: sechs Positionen, geplant und bisher ausgegeben in EUR Tausend |
| [carrier-notes.docx](lab-03-cowork-projects/carrier-notes.docx) | Die Notizen des Einkaufs zu den drei Frachtführern, den offenen Risiken und der Entscheidung, die der Vorstand treffen muss |
| [vienna-hub-project-rules.docx](lab-03-cowork-projects/vienna-hub-project-rules.docx) | Die vier Regeln des Launches: Publikum, Name des Standorts, Format für Beträge und Daten, Form der Dokumente |

> Jeder Task in diesem Lab verbraucht Copilot Credits. Das Lab führt fünf kurze Tasks aus.

## Übung 1: Das Project Vienna Hub Launch anlegen

Ein Project bündelt die Tasks einer Arbeit. Legen Sie es vor dem ersten Task an, damit jeder Task des Launches ab seiner ersten Nachricht dazugehört.

### Schritt 1: Cowork öffnen

Öffnen Sie [Microsoft 365 Copilot Cowork](https://copilot.cloud.microsoft/cowork). Lassen Sie oben in der linken Navigation den Tab **Home** ausgewählt. Projects funktionieren in Chat und in Cowork; dieses Lab führt seine Tasks in Cowork aus, das Sie mit dem Umschalter **Chat** / **Cowork** im Nachrichtenfeld wählen.

**Erwartetes Ergebnis:** Die Startseite von Cowork ist offen, und die linke Navigation zeigt die Überschrift **Projects**; solange es noch keine Projects gibt, steht darunter der Link **Add project here**.

### Schritt 2: Das Project anlegen

1. Fahren Sie in der linken Navigation mit der Maus über die Überschrift **Projects** und wählen Sie das **+**, das erscheint (Tooltip **New project**). Ohne Projects öffnet **Add project here** denselben Dialog.
2. Geben Sie im Dialog **New project** unter **Project name** `Vienna Hub Launch` ein.
3. Wählen Sie eine Farbe aus der Farbreihe.
4. Wählen Sie **Create**.

**Erwartetes Ergebnis:** Copilot öffnet das neue Project. Die Seite zeigt die Eingabe **Ask about this project** mit einem Umschalter **Chat** / **Cowork** und die Tabs **Recent**, **Outputs** und **Project context**; unter **Recent** steht "No chats or tasks yet", und **Vienna Hub Launch** erscheint in der linken Navigation unter **Projects**.

## Übung 2: Dem Project seine Regeln geben

Die Regeln des Projects halten fest, was jeder Task dieser Arbeit beachten muss: das Publikum, die Begriffe, das Format. Sie liegen als Datei im Kontext des Projects, und Cowork liest diese Datei zu Beginn jedes Tasks im Project. Microsoft Learn beschreibt für Projects noch einen Eintrag **Edit instructions**, doch das Menü **...** des Projects zeigt ihn nicht mehr (geprüft am 2026-12-10).

### Schritt 1: Die Regeldatei hinzufügen

1. Öffnen Sie auf der Seite des Projects den Tab **Project context**, der leer "No context yet" zeigt.
2. Wählen Sie **Upload files** (oder **Add to project context**, das **+**) und wählen Sie `vienna-hub-project-rules.docx`. Die Datei enthält diese vier Regeln:

```text
This project is the Grey Logistics Vienna Hub launch. Every document goes to the Grey Logistics leadership board.
Call the site "Vienna Hub", never "Vienna warehouse" or "the new site".
Report money in EUR thousands and dates as DD Mon YYYY, for example 07 Dec 2026.
Keep every document to one page, lead with the decision the board has to make, and end with a section titled "Open risks".
```

**Erwartetes Ergebnis:** **Project context** listet `vienna-hub-project-rules.docx` mit dem Untertitel "File · Now".

## Übung 3: Den ersten Task im Project ausführen

Ein Task, den Sie auf der Seite des Projects starten, gehört zum Project und liest dessen Regeldatei und den übrigen verfügbaren Kontext.

### Schritt 1: Das Status Briefing zum Launch anfordern

1. Stellen Sie auf der Seite des Projects **Vienna Hub Launch** den Umschalter in **Ask about this project** auf **Cowork** und wählen Sie in der Eingabe **+**, dann **Upload images and files**, und wählen Sie `vienna-hub-launch-plan.xlsx`.
2. Senden Sie diesen Prompt:

```text
Read vienna-hub-launch-plan.xlsx and write the weekly launch status brief as a Word document named vienna-hub-status-brief.docx. Cover every milestone that is at risk with its owner and due date, and compare planned and actual spend for each budget line.
```

**Erwartetes Ergebnis:** Cowork prüft zuerst die Einstellungen des Projects und liest `vienna-hub-project-rules.docx` ("The project has a rules document; let me read it before building"), dann liest es beide Blätter, benennt den Task etwa "Vienna Hub Weekly Launch Status Brief" und erstellt `vienna-hub-status-brief.docx`. Der Prompt erwähnt weder den Vorstand noch die Benennung noch das Format, und trotzdem folgt das Briefing den Regeln des Projects: Es beginnt mit einem Abschnitt "Decision for the board", nennt den Standort "Vienna Hub", gibt Beträge in EUR Tausend an (die Position für das Warehouse Management System mit 291 gegenüber geplanten 260), schreibt Daten wie 20 Nov 2026, passt auf eine Seite und endet mit **Open risks**.

### Schritt 2: Task und Datei im Project finden

1. Kehren Sie zur Seite des Projects zurück, indem Sie in der linken Navigation unter **Projects** den Eintrag **Vienna Hub Launch** wählen.
2. Sehen Sie sich die Tabs **Recent**, **Outputs** und **Project context** an.

**Erwartetes Ergebnis:** **Recent** listet den Task des Status Briefings mit einem Chip `vienna-hub-status-brief.docx`. **Outputs** zeigt die Datei als Vorschaubild, mit einer Listenansicht und einer Suche; ein Klick öffnet das Dokument. **Project context** listet die Regeldatei und `vienna-hub-launch-plan.xlsx`, die Datei, die Sie im Task hochgeladen haben, mit dem Untertitel "From Vienna Hub Weekly Launch Status Brief".

## Übung 4: Das Project erweitern

Ein Project sammelt mehr als einen Task. Fügen Sie auf der Seite des Projects einen zweiten Task hinzu und holen Sie dann einen Chat herein, der außerhalb begonnen hat.

### Schritt 1: Das Entscheidungsmemo zu den Frachtführern schreiben

1. Beginnen Sie auf der Seite des Projects eine neue Anfrage mit dem Umschalter auf **Cowork**: Wählen Sie **+** > **Upload images and files** und wählen Sie `carrier-notes.docx`.
2. Senden Sie diesen Prompt:

```text
Read carrier-notes.docx and write a decision memo for the Pannonia Express question as a Word document named vienna-hub-carrier-decision.docx. Set out both options, the cost of each and what happens on opening day if no decision is made by the deadline.
```

**Erwartetes Ergebnis:** `vienna-hub-carrier-decision.docx` beginnt mit einem Abschnitt "Decision required": den Tarif von Pannonia Express genehmigen, 9 Prozent über Budget, oder die Ostrouten auf die Ausweichlösung AlpenLink Transport mit 30 Prozent mehr Kapazität umstellen, bis zur Frist am 20 Nov 2026, mit beiden Optionen nebeneinander in einer Tabelle. Auch dieses Memo folgt den Regeln des Projects, ohne dass Sie es sagen: eine Seite, "Vienna Hub" und ein Abschnitt **Open risks**, der die Scanner-Firmware und die Winterbeschränkungen auf der A4 nennt. Zurück auf der Seite des Projects listet **Recent** zwei Tasks, **Outputs** beide Dateien und **Project context** die Regeldatei und beide hochgeladenen Dateien.

### Schritt 2: Einen Chat außerhalb des Projects beginnen

1. Wählen Sie in der linken Navigation **New**, außerhalb des Projects, damit der Task zu keinem Project gehört, und stellen Sie den Umschalter im Nachrichtenfeld auf **Cowork**.
2. Senden Sie diesen Prompt:

```text
List five questions a logistics operations lead should ask a regional freight carrier before signing a one-year contract.
```

**Erwartetes Ergebnis:** Cowork antwortet in einem neuen Task mit fünf Fragen und benennt ihn etwa "Freight Carrier Contract Due Diligence Questions". Der Task erscheint in der linken Navigation unter **Recent**, aber nicht in **Vienna Hub Launch**.

### Schritt 3: Den Chat ins Project holen

1. Öffnen Sie das Project **Vienna Hub Launch**.
2. Wählen Sie im Tab **Recent** das **+** neben dem Suchsymbol (Tooltip **Add existing chats**). Ein leeres Project zeigt stattdessen unter "No chats or tasks yet" den Link **Add existing chats**.
3. Suchen Sie im Dialog **Add chats to Vienna Hub Launch** den Chat mit den Fragen an die Frachtführer, bei Bedarf mit **Search chats and tasks**, markieren Sie ihn (der Zähler springt von "0 selected" auf "1 selected") und wählen Sie **Add**.

**Erwartetes Ergebnis:** Der Chat erscheint im Tab **Recent** des Projects neben den zwei früheren Tasks und verschwindet aus der Liste **Recent** in der linken Navigation. Ein Chat, der schon zu einem anderen Project gehört, ließe sich im Dialog nicht markieren.

### Schritt 4: Den Chat wieder herausnehmen

1. Öffnen Sie im Tab **Recent** des Projects das Menü **...** des Chats mit den Fragen (**Rename**, **Remove from project**, **Delete**).
2. Wählen Sie **Remove from project**. Das wirkt sofort, ohne Rückfrage.

**Erwartetes Ergebnis:** Der Chat verschwindet aus dem Tab **Recent** des Projects. Seine Unterhaltung wird nicht gelöscht: Sie steht wieder unter **Recent** in der linken Navigation.

## Übung 5: Sehen, wo die Regeln aufhören

Die Regeldatei gehört zum Kontext des Projects. Dieselbe Anfrage außerhalb des Projects sieht sie nie und bekommt nur Ihre persönlichen Instructions.

### Schritt 1: Das Status Briefing außerhalb des Projects ausführen

1. Wählen Sie in der linken Navigation **New**, außerhalb des Projects, und stellen Sie den Umschalter im Nachrichtenfeld auf **Cowork**.
2. Wählen Sie **+** > **Upload images and files** und wählen Sie `vienna-hub-launch-plan.xlsx`.
3. Senden Sie denselben Prompt wie in Übung 3:

```text
Read vienna-hub-launch-plan.xlsx and write the weekly launch status brief as a Word document named vienna-hub-status-brief.docx. Cover every milestone that is at risk with its owner and due date, and compare planned and actual spend for each budget line.
```

**Erwartetes Ergebnis:** Cowork schreibt ein Briefing aus denselben Daten, aber nichts sagt ihm etwas über den Vorstand, die Grenze von einer Seite oder den Abschnitt **Open risks**, also folgt es seinen eigenen Standards. Im Testlauf begann es mit "Summary", schrieb Daten als "7 December 2026", lief über zwei Seiten und endete mit "Next steps", ohne **Open risks**. Legen Sie die beiden Dokumente nebeneinander: Nur das aus dem Project beginnt mit der Entscheidung für den Vorstand. Die neue Datei erscheint nicht unter **Outputs** von **Vienna Hub Launch**.

## Übung 6: Das Project aufräumen

### Schritt 1: Das Project umbenennen und seine Farbe ändern

1. Öffnen Sie das Project, öffnen Sie **More actions** und wählen Sie **Edit project**.
2. Ändern Sie den Namen auf `Vienna Hub Launch 2026`, wählen Sie eine andere Farbe und dann **Save**.

**Erwartetes Ergebnis:** Der Kopf der Project-Seite zeigt den neuen Namen und die neue Farbe; die linke Navigation kann noch eine Weile den alten Namen zeigen, auch nach einem Neuladen. Die Regeldatei unter **Project context** bleibt unverändert: **Edit project** ändert nur, wie das Project aussieht.

### Schritt 2: Das Project archivieren und wiederherstellen

1. Öffnen Sie **More actions** und wählen Sie **Archive**. Der Dialog lautet "Archive Vienna Hub Launch 2026? The project will be moved to Archived. You can restore it anytime." Bestätigen Sie mit **Archive**.
2. Cowork öffnet die Seite der Projects mit den Tabs **Active** und **Archived**. Wählen Sie **Archived**.
3. Öffnen Sie **Vienna Hub Launch 2026**, öffnen Sie **More actions** und wählen Sie **Restore**. Das wirkt sofort, ohne Rückfrage.

**Erwartetes Ergebnis:** Nach **Archive** verschwindet das Project aus der linken Navigation und steht unter **Archived**, wo sich seine Seite weiter öffnen lässt. Nach **Restore** ist es wieder unter **Active** und in der Navigation, mit seiner Regeldatei, seinen Tasks und beiden Dateien unter **Outputs**.

## Zusammenfassung

Sie haben einen Launch, der sich über mehrere Tasks erstreckt, als ein Cowork Project geführt. Die Regeldatei des Projects hat Publikum, Begriffe und Format einmal festgelegt, und jeder Task, der auf der Seite des Projects begann, ist ihnen gefolgt, während dieselbe Anfrage außerhalb des Projects es nicht tat. **Outputs** hat die Dateien jedes Tasks gesammelt, ein Chat von außen ist dem Project beigetreten und wieder gegangen, ohne seine Unterhaltung zu verlieren, und das Archivieren hat die fertige Arbeit aus dem Weg geräumt, ohne sie zu löschen.

Mehr dazu in [Organizing Work with Projects](../../demos/06-cowork/04-projects/readme.md) und in [Projects in Copilot Cowork und Chat verwenden](https://learn.microsoft.com/de-de/copilot/cowork/cowork-projects).

Weiter mit [Lab 04: Ihr erstes Cowork Plugin bauen](lab-04-cowork-plugins-de.md).
