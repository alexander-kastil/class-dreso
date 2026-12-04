# Present: Ask Mid-Task and Run Long Jobs with the Food Catalog Server

**Guide:** [Ask Mid-Task and Run Long Jobs with the Food Catalog Server](demo-elicitation-and-tasks.md)

**Agents:** Food Catalog plugin in Copilot Cowork, food-catalog server in Claude Code

- A demand within stock books at once; above stock the server asks for a date and a confirmation.
- Accept with the box ticked books; decline, cancel or an unticked box books nothing.
- The reorder check returns a task ID at once and reports `checked n of m items`.
- A client without tasks gets the same result synchronously.
