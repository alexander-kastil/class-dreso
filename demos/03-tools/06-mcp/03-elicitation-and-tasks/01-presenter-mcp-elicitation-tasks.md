# Present: Ask Mid-Task and Run Long Jobs with the Food Catalog Server

**Guide:** [Ask Mid-Task and Run Long Jobs with the Food Catalog Server](01-demo-mcp-elicitation-tasks.md)

**Agents:** Food Catalog plugin in Copilot Cowork, food-catalog server in Claude Code

A demand above stock needs a human decision before it is booked, and the reorder check takes longer than a chat wants to wait. You show both MCP extensions of the Food Catalog server in Cowork: `submit_demand` asks a question in the middle of the call, and `run_reorder_check` runs as a task that reports progress.

1. Add the server to Cowork as a plugin connector
2. A demand within stock books at once
3. A demand above stock asks for a delivery date
4. Decline and an unticked box book nothing
5. Run the reorder check as a task
6. See the same tool without tasks
