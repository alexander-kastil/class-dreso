---
slide: "06-02"
topic: 06-plugins
title: "Plugin skills: loading and sharing"
subtitle: "Beside built-in skills, shared by scope"
layout: diagram
media-source: opus-svg
media-file: demos/06-cowork/pptx/images/06-02-where-plugins-fit.svg
order: 25
source: demos/06-cowork/06-plugins/readme.md
---

# Plugin skills: loading and sharing

## Content

- A plugin package holds `manifest.json`, icons and a `skills/` folder
- Upload it under **Customize > Add > Upload**, published to Only you
- Each plugin skill loads with a **Reviewed custom skill** step
- It joins **Plugins** in the Workspace panel beside built-in skills
- Specific users need **no admin**; the whole organization needs approval

## Speaker Notes

This slide shows how a plugin's skills join a task and how far a plugin you upload reaches. The diagram shows the five sources that feed the skills Cowork can load.

The package: a plugin is a Microsoft 365 app package with manifest.json, two icons and a skills/ folder of SKILL.md folders, zipped with manifest.json at the root. Upload it under Customize > Add > Upload and keep Only you in the Publish dialog.

Loading: each plugin skill loads with a Reviewed custom skill step when the task calls for it. There is no separate mode to switch into.

Plugins list: the skill appears under Plugins in the Workspace panel as the plugin name with the skill in brackets, next to built-in skills such as Word. A built-in skill can combine the plugin's drafts into the final document.

Sharing: Only you and Specific users in your organization need no admin, while publishing to the whole organization waits for admin approval. Public store listings go through Partner Center.
