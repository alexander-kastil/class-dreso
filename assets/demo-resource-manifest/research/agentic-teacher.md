Progress: 0/2 · compare the two sides on tools, endpoints, schemas and deployment

Progress: 1/2 · touch points marked by side

| Aspect | D:\git-customers\agentic-teacher (course platform) | D:\git-classes\Build Cloud Native Apps\src (teleprompter and MCP) |
| --- | --- | --- |
| Tools | None. No MCP server; the API is REST only (`CourseEndpoints.cs:14`). | Four read-only MCP tools: `list_classes`, `get_class_teach`, `get_class_text`, `get_class_image` (`ClassTools.cs:9-37`). |
| Endpoints | `GET /api/courses`, `/api/courses/{slug}`, `/api/modules/{id}`, `/api/labs/{id}`, `/api/demos/{id}`, plus auth, users, roles, permissions (`CourseEndpoints.cs:14-132`). Dev port 5174. | `POST /mcp` only (`Program.cs:14`). Dev port 5056 (`agentic-teacher-mcp.http:1`); container port 5250 (`Dockerfile:12`). |
| Schemas | Database rows: Course, Module, Slide, QuizQuestion, Lab and Demo, each Lab and Demo with `MarkdownContent` (`Models/Lab.cs`, `Demo.cs`). | JSON file `teach/1`: `course{}` and `modules[]` with transcripts, slides and video paragraphs (`.teach` lines 1-40). No lab or demo key was seen in those lines. |
| Auth | Entra ID plus local JWT and an `AdminOnly` policy (`Program.cs:44-91`). | One `X-Api-Key` header, the key a constant in code (`ApiKeyMiddleware.cs:6-7`). |
| Storage | SQL Server `ai-teacher` plus Azure blob (`appsettings.json:9-15`). | Filesystem `classes/` (`Program.cs:4-5`) plus blob SAS links inside the `.teach`. |
| Client | Angular 22 SPA (`readme.md:8`). | Plain HTML, CSS and JS, no build (`src/agentic-teacher/player.js`). |
| Config | `ConnectionStrings`, `Media`, `Cors`, `Auth`, `AzureAd` (names only). | `Logging` and `AllowedHosts` only. |
| Deployment | API on Azure App Service, UI on Azure Static Web Apps (`.claude/rules/deploy.md:3-4`). No Dockerfile or workflow in the repo. | Docker image to GHCR; GitHub Actions deploys to the Hetzner green slot on push to master (`.github/workflows/agentic-teacher-hetzner-mcp-green.yml`; `CLAUDE.md:35`). Compose maps `127.0.0.1:8168:5250`. |

Touch points, with the side that carries each:

1. Read labs and demos by id, with `MarkdownContent`: customer, `src/agentic-teacher-mcp/Endpoints/CourseEndpoints.cs:114-132`.
2. Read a module with its lab and demo lists: customer, `CourseEndpoints.cs:89-96`.
3. Write the seed: customer, `src/agentic-teacher-mcp/appsettings.json:16-19` and `assets/courses/<class>/course.json`.
4. Write the import: customer, `class-creation/masterclass/import-masterclass.mjs`.
5. Check labs: customer, `labs/<name>/eval.json` and `tools/teacher-eval/run-eval.mjs`.
6. Read a text file of a class through MCP: Build, `src/agentic-teacher-mcp/ClassTools.cs:17-21` (`get_class_text`). Read-only.
7. Write or check class metadata: Build, `classes/<slug>/class-metadata.json` (`README.md:8`).
8. Write or check module entries: Build, the `modules[]` in `classes/build-cloud-native-apps/teaching/build-cloud-native-apps.teach` (lines 9-22).
9. Upload a class: Build, `python cli/classupload.py upload classes/<slug>/teaching` (`README.md:46-47`).

Not found: any demo or lab resource schema in either side (requirements, environment, roles or deployments). The `.teach` file was read only to line 40, and `class-metadata.json` was not read.

Progress: 2/2 · report