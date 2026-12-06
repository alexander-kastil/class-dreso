# Foundry IQ Knowledge Base for the Microsoft IQ Lab

The lab [Ground an Agent in the Hosted Foundry IQ Knowledge Base](../labs/03-tools/10-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq-copilot.md) connects every participant's agent to one knowledge base built for the class. Build it once before the session and give the class accounts read access, so participants sign in with their own identity and nobody shares a key.

## What to Build

| Item | Value |
| --- | --- |
| Storage account container | `aurora-sourcing` with [sourcing-policy.docx](../labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard/sourcing-policy.docx) and [supplier-incidents.docx](../labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard/supplier-incidents.docx) |
| Azure AI Search service | A region that supports agentic retrieval; the Foundry tutorial uses Basic or higher |
| Foundry project | Any project in the [Foundry portal](https://ai.azure.com) with the **New Foundry** toggle on |
| Knowledge base | `aurora-sourcing-kb`, one Azure Blob Storage knowledge source on the container `aurora-sourcing` |

## Steps

1. In the [Azure portal](https://portal.azure.com), create the container `aurora-sourcing` in a storage account and upload the two files.
2. In the Foundry portal, open the project, select **Build** > **Knowledge**, and connect or create the Azure AI Search service.
3. Create the knowledge base `aurora-sourcing-kb` with one Azure Blob Storage knowledge source on the container, and add these retrieval instructions:

```text
The content is the Aurora Provisions sourcing policy SP-14 for the 2026 organic green tea contract and the supplier incident log. Prefer the policy for rules and the incident log for severity and status. Quote rule numbers such as R3 and incident IDs such as INC-2214.
```

4. Wait until the knowledge source reports both documents as processed.
5. In the Azure portal, open the search service, select **Access control (IAM)**, and assign the role **Search Index Data Reader** to a security group that holds every class account.
6. Copy the URL from the search service **Overview** and share it with the participants as the lab's endpoint.

## Check

Sign in to Copilot Studio with one class account, create a Microsoft Copilot harness agent, and add **Foundry IQ** with **Microsoft Entra ID Integrated** and the endpoint. The knowledge base `aurora-sourcing-kb` appears in the list, and the question "Which suppliers are ineligible because of an open incident?" returns Harbor Leaf Trading and Lowfield Commodity Group under R3.

## Cost

The search service bills for every hour it runs, whether or not the class uses it. Create it a day before the session and delete the resource group after the class.
