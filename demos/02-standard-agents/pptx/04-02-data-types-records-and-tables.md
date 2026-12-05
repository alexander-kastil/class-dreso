---
slide: "04-02"
topic: 04-power-fx
title: "Data Types, Records and Tables"
subtitle: "Literals, records, tables and JSON in Power Fx"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/04-02-data-types-records.svg
order: 14
source: demos/02-standard-agents/04-power-fx/readme.md
---

# Data Types, Records and Tables

## Content

- A literal's format tells Power Fx its **type**
- Wrap choice values in `Text()` before comparing them
- **Filter**, **LookUp** and **Concat** work on records and tables
- **Parse value** turns a JSON string into a typed record

## Speaker Notes

Inputs from cards, connectors and flows arrive as typed values, records and tables, and formulas treat them by type.

Literals: a string goes in quotes, a Boolean is true or false, and a record or table uses braces and brackets. Dates come from Date, Time or DateTimeValue, and Blank() stands for no value.

Choice values: they have no literal form. Wrap a multiple-choice or prebuilt entity variable in Text() before you compare it or join it to a string.

Records and tables: First and Last pick one record, Filter and LookUp find matching records, and CountRows counts them. Concat joins one column into a single line of text for a message.

JSON: the Parse value node turns a JSON string into a typed record with IntelliSense, while ParseJSON returns a dynamic value whose fields you convert with Text or Value. Call JSON() once, where a value leaves the agent, because a second call escapes the text twice.
