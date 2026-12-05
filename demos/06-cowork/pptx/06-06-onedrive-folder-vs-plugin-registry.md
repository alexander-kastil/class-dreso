---
slide: "06-06"
topic: 06-plugins
title: "OneDrive Cowork folder vs. plugin registry"
subtitle: "Your skills and work live there, uploaded plugins do not"
layout: diagram
media-source: opus-svg
media-file: demos/06-cowork/pptx/images/06-06-plugin-registry.svg
order: 29
source: demos/06-cowork/06-plugins/readme.md
---

# OneDrive Cowork folder vs. plugin registry

## Content

- An uploaded plugin goes to your tenant's **plugin registry**
- **Only you** scopes it to your account, not to a folder
- Find it on **Agents & Plugins** > **Cowork** > **Added**
- Documents/Cowork holds **Skills**, **Projects** and **Tasks**
- Need the files again? Download the **zip** again

## Speaker Notes

Users who upload a plugin often look for it next to their custom skills in OneDrive and find nothing. This slide shows where an uploaded plugin really goes and what the OneDrive Cowork folder holds instead.

Plugin registry: Cowork publishes the uploaded zip as a Microsoft 365 app to the organization's plugin registry, the same catalog that holds Teams apps and Copilot agents. No file is written to OneDrive.

Only you: the choice in the Publish dialog sets who can use the plugin. Only you scopes it to your own account; it does not pick a storage place.

Agents & Plugins: the plugin shows on the Agents & Plugins page under Cowork, in the Added row, with its skills and an on and off switch. Admins see it in the Microsoft 365 admin center under Agents, All agents or Tools.

The OneDrive folder: Documents/Cowork is the durable folder Cowork keeps for you across sessions. It holds Skills with your custom skills, Projects, Tasks, sessions and an AGENTS.md note that tells the agent the folder is read-only to it.

Getting the files back: Cowork offers no download of an installed plugin, so keep the zip or download it again from where you got it.
