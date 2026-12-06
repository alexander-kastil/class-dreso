# Present: Give the Canteen Agent Live Stock from a REST API

**Guide:** [Give the Canteen Agent Live Stock from a REST API](01-rest-api-custom-connector-standard-demo.md)

**Agents:** [CS-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/overview)

CS-Food Stock Buddy calculates orders from a sample stock table that never changes. You turn the food catalog's OpenAPI file into the CS-Food Catalog custom connector, give the agent three tools from it, and replace the sample stock with the live list.

1. Create [CS-Food Catalog](https://make.powerapps.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/customconnectors) from the OpenAPI file
2. Turn three operations into CS- tools in the [CS-Gets all food](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/actions-adaptive/5d695fe0-107e-4baf-acee-326492ab4c1e/details) tool
3. Connect the tools and read the live stock in the [CS-Gets all food](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/actions-adaptive/5d695fe0-107e-4baf-acee-326492ab4c1e/details) tool

```text
What do we have in stock, and how far is each dish above its minimum stock?
```

4. Feed the order calculation with live stock in the [Calculate order quantity](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/bc74a1e2-9a96-4517-905c-48004ccaf9a9) topic
5. Book a delivery and add a dish in the [CS-Add food](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/actions-adaptive/cc9cbaf5-ee75-4c39-bead-11f00f336c7c/details) tool

```text
We just received 12 portions of Schweinshaxe mit Kraut. Add them to the stock.
```

```text
Two portions of Pad Ka Prao spoiled. Take them off the stock.
```

```text
Add a new dish: Apfelstrudel, 6.90 euro, Viennese apple strudel with vanilla sauce, 15 portions in stock, minimum 4.
```
