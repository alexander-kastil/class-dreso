---
presents: demo-elicitation-and-tasks.md
budget: 7 min
beats: 4
---

# Present: Ask Mid-Task and Run Long Jobs with the Food Catalog Server

**Guide:** [Ask Mid-Task and Run Long Jobs with the Food Catalog Server](demo-elicitation-and-tasks.md) · runs in Copilot Cowork and Claude Code · each beat links the exercise holding its prompt

**Agent:** The Food Catalog plugin in Copilot Cowork, and the `food-catalog` server in Claude Code

**Initial prompt** (attach nothing; sent in Exercise 3, after the plugin is uploaded):

```text
Submit a food demand for 500 portions of Wiener Schnitzel.
```

### Beat 1: Within stock, no question (1 min)

**Navigate:** Cowork > **Customize** > **Add** > **Upload** · Cowork chat · [Exercise 1](demo-elicitation-and-tasks.md#exercise-1-add-the-server-to-cowork-as-a-plugin-connector) · [Exercise 2](demo-elicitation-and-tasks.md#exercise-2-a-demand-within-stock-books-at-once)
**What is there:** the Food Catalog connector listing its tools, then one portion of Wiener Schnitzel booked with a demand number and no form.

### Beat 2: Above stock, the server asks (2 min)

**Navigate:** Cowork chat · the form · [Exercise 3](demo-elicitation-and-tasks.md#exercise-3-a-demand-above-stock-asks-for-a-delivery-date)
**What is there:** a native form with **Delivery date** and **Book the demand anyway**; after submit the demand is booked with the date.

### Beat 3: Decline books nothing (2 min)

**Navigate:** Cowork chat · **Decline** · unticked submit · [Exercise 4](demo-elicitation-and-tasks.md#exercise-4-decline-and-an-unticked-box-book-nothing)
**What is there:** the answer `Nothing booked` and no demand number; the server, not the client, defines what each answer means.

### Beat 4: A task with a status (2 min)

**Navigate:** terminal > `claude` > `/tasks` · [Exercise 5](demo-elicitation-and-tasks.md#exercise-5-run-the-reorder-check-as-a-task) · [Exercise 6](demo-elicitation-and-tasks.md#exercise-6-see-the-same-tool-without-tasks)
**What is there:** one dish lowered below its minimum first, then the reorder check as a task with `checked n of m items`, then the list with reorder quantities; in Cowork the same tool answers in one response.
