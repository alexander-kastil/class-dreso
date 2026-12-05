---
paths:
  - "demos/*/pptx/**"
  - "demos/pptx/**"
---

# Decks

Facts for the global create-pptx skill (`references/gamma-deck.md`) and the `/create-repo-pptx` command. The json block is the input of `scripts/repo_decks.py`; keep it in step with the lists below.

```json
{
  "modules": "demos/*/pptx",
  "portraits": "demos/pptx/portraits.json",
  "footer": "Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio",
  "gammaTemplate": "g_dnrfhnxxzj9ligv",
  "themeId": "idege54tfobdv2k",
  "rawBase": "https://raw.githubusercontent.com/alexander-kastil/class-dreso/master",
  "deliverTo": "E:/Onedrive/OneDrive - Integrations IT Solutions/Classes/dreso"
}
```

## Content

- Slides present the theory of each topic in general terms: titles name the technical terms, never marketing phrases, and no slide refers to the class labs or demos (owner, 2026-12-05).
- Each lab gets exactly one lab slide (`90-NN`); no other slide mentions a lab.

## Photos

- Audience: software engineers, solution architects and Power Platform makers who build agents for business teams.
- Business case: business teams whose agents are built, published, monitored and governed in a company tenant; people, roles and documents stay generic to that setting.
- Never shown: readable UI, product logos, code on screens, server rooms.
- Module-slide portraits: `demos/pptx/portraits.json`.

## Build

- Footer: `Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio` (the class readme title).
- Gamma template: Professsional Process Review, `g_dnrfhnxxzj9ligv`. Theme: Integrations House, `idege54tfobdv2k`, for `generate` only: `generate_from_template` refuses a saved theme, so template calls pass no `themeId`.
- The repo is public, so Gamma reads the images from raw GitHub URLs once they are pushed.

## Delivery

- Class OneDrive folder: `E:\Onedrive\OneDrive - Integrations IT Solutions\Classes\dreso`. It still holds decks under the old module numbering (`04-cs-advanced`, `05-cs-evaluations`, `06-cs-maintaining`, `07-cowork`, `08-autopilot`).
