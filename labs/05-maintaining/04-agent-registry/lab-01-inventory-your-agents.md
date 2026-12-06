# Inventory the Agents in Your Tenant

An audit asks for a list of every agent, its owner and where people reach it, and the list has to be right. In this lab you build that inventory for the class tenant from the agent registry, and you mark the agents that need an owner.

What you practice here: turning a registry into an inventory someone else can check.

Duration: about 30 minutes.

## What You Build

An Excel workbook `agent-inventory.xlsx` in your OneDrive with one row per agent and a short findings section.

## Prerequisites

- An admin role that opens **Agents** in the Microsoft 365 admin center
- An agent you built in this class, published in the class tenant

## Step 1: Set up the workbook

1. Create `agent-inventory.xlsx` in your OneDrive with these column headers in row 1:

   ```text
   Agent | Publisher type | Platform | Owner in registry | Owner in Copilot Studio | Needs attention
   ```

Expected: an empty table with six columns.

## Step 2: Read the registry totals

1. Open the [Microsoft 365 admin center](https://admin.microsoft.com) and select **Agents** > **All agents** > **Registry**.
2. Under the table, write a findings row with the counts on **Total agents**, **Agents at risk** and **Agents without owners**.

Expected: three numbers in the findings row.

## Step 3: Fill the inventory

1. Filter **Platform** to Copilot Studio and add one row per agent to the workbook, up to ten agents.
2. Change the filter to Microsoft Foundry, then to Agent Builder in Microsoft 365 Copilot, and add those agents.
3. Search for your own agent by name. If it is missing, open it in Copilot Studio, choose **See agent in Microsoft 365**, and search again.
4. Open your agent's **Details** tab and add its Entra Agent ID to your row.

Expected: one row per agent with publisher type, platform and the owner the registry shows, your own agent included.

## Step 4: Mark what needs attention

1. For your own agent and two others, open them in Copilot Studio and fill **Owner in Copilot Studio**.
2. Select the **Agents without owners** card and write `no owner` in **Needs attention** for each agent it lists.
3. In the findings, note every agent whose two owner columns disagree.

Expected: the agents that need an owner are marked, and the findings name the agents where the registry and Copilot Studio disagree.

## Check Your Work

- [ ] Every row has a publisher type, a platform and an owner or a dash.
- [ ] Your own agent is in the workbook with its Entra Agent ID.
- [ ] The findings name the three card counts and any owner disagreement.
