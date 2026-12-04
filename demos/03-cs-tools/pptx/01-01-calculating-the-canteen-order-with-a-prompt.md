---
slide: "01-01"
topic: 01-prompts
title: "Calculating the canteen order with a prompt"
subtitle: "CS-Food Stock Buddy passes demand and stock as JSON"
layout: split-code
media-source: existing
media-file: demos/03-cs-tools/pptx/images/01-01-calculating-the-canteen-order-with-a-prompt.jpg
order: 3
source: demos/03-cs-tools/01-prompts/readme.md
deck-slide: 7
---

# Calculating the canteen order with a prompt

## Content

- The topic binds both inputs with **JSON()** and reads the answer from the output's `text` field
- kind: InvokeAIBuilderModelAction

```text
- kind: InvokeAIBuilderModelAction
  input:
    binding:
      foodDemand: =JSON(Global.orderDemand)
      foodStock: =JSON(Topic.foodStock)
  output:
    binding:
      predictionOutput: Topic.orderQuantityRecord
```

## Speaker Notes

A prompt is a reusable, single-turn instruction to a model that the agent calls like any other tool. Here it takes over the arithmetic someone used to do by hand: holding the canteen's demand against the stock list.

The rule: order quantity is demand plus minimum stock minus stock in hand, never below zero. With 40 Wiener Schnitzel demanded, 30 in stock and a minimum of 6, the prompt orders 16.

The binding: the topic passes Global.orderDemand and Topic.foodStock through JSON(), so the prompt receives two JSON texts. It reads the answer from the text field directly, because wrapping that in JSON() again escapes it a second time.

The stand-in: a node named Set sample stock holds nine rows with the API's field names. The REST API topic later replaces that one node with a live call and leaves the prompt untouched.

The orchestrator path: as a tool with the description Calculate food to order, the same prompt can also run without the topic. Then the model fills the inputs itself or asks for missing values, which is why the topic carries the real data.
