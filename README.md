# JobBoard Platform — Copilot Build Package

This repo is pre-loaded with everything GitHub Copilot needs to build the
JobBoard platform end-to-end with minimal human intervention: a fixed
architecture, an exact domain model, a locked API contract, a database
schema spec, and a sequenced, acceptance-criteria-driven task backlog.

## What's in here

```
.github/copilot-instructions.md   ← read automatically by Copilot in VS/VS Code/GitHub
docs/00-ARCHITECTURE.md           ← the architectural decisions and why
docs/01-DOMAIN-MODEL.md           ← exact entity/enum definitions
docs/02-API-CONTRACT.md           ← exact endpoint list, auth, request/response shapes
docs/03-DATABASE-SCHEMA.md        ← EF Core configuration spec, indexes, seed data
docs/TASKS.md                     ← the backlog — work through it top to bottom
```

## How to use this with GitHub Copilot

### Option A — Copilot Chat / inline suggestions in Visual Studio or VS Code
1. `git init` this folder (or push it as a new empty repo and clone it),
   open it in Visual Studio 2026 / VS Code.
2. Copilot automatically picks up `.github/copilot-instructions.md` as
   repo-wide context for every chat and inline suggestion.
3. Open `docs/TASKS.md`. In Copilot Chat, ask: *"Implement TASK-001 from
   docs/TASKS.md, following .github/copilot-instructions.md and
   docs/00-ARCHITECTURE.md exactly."*
4. After each task completes, verify the Acceptance Criteria checklist,
   check the box in `docs/TASKS.md`, commit, and move to the next task with
   the same prompt pattern (swap the task ID).
5. You can batch this: *"Work through TASK-002 to TASK-006 in
   docs/TASKS.md sequentially, committing after each one, following the
   Definition of Done in copilot-instructions.md."*

### Option B — GitHub Copilot coding agent (autonomous, on GitHub.com)
1. Push this repo to GitHub.
2. Convert each `TASK-0XX` block in `docs/TASKS.md` into a GitHub Issue
   (title = task name, body = the task description + acceptance criteria).
   You can do this in bulk by asking Copilot Chat: *"Read docs/TASKS.md and
   create one GitHub issue per task using the gh CLI, in order, labeled by
   phase."*
3. Assign each issue to `@copilot`. The coding agent will read
   `.github/copilot-instructions.md` automatically, open a PR per issue, and
   you (or a required reviewer) approve/merge.
4. Because tasks are dependency-ordered and each is self-contained with its
   own acceptance criteria, the agent doesn't need mid-task clarification —
   assign them in order and let each PR merge before assigning the next.

## Prerequisites

- .NET 10 SDK
- SQL Server (local, LocalDB, or Docker) for development;
  Testcontainers handles this automatically for the test suite
- Azure subscription (only needed for Phase 7 — CI/CD deployment tasks)

## Local dev quick start (once TASK-001 through TASK-015 are done)

```bash
# Restore & build
dotnet restore
dotnet build

# Apply migrations
dotnet ef database update \
  --project src/JobBoard.Infrastructure \
  --startup-project src/JobBoard.API

# Run API
dotnet run --project src/JobBoard.API

# Run Client (separate terminal)
dotnet run --project src/JobBoard.Client

# Run all tests
dotnet test
```

## Required secrets (for Phase 7 CI/CD — see TASK-030)

Set these as GitHub repo secrets before running the CD workflow:
- `AZURE_WEBAPP_PUBLISH_PROFILE`
- `AZURE_STATIC_WEB_APPS_API_TOKEN`
- `AZURE_SQL_CONNECTION_STRING`
- `JWT_SIGNING_KEY`

## Ground rules baked into this package

- Copilot must follow `docs/TASKS.md` in order — tasks are dependency-sequenced.
- Every task has a hard Definition of Done (build clean, tests pass, no
  suppressed nullable warnings, no EF entities crossing the API boundary).
- Architecture, domain model, and API contract are **fixed** — Copilot
  should implement them as specified, not redesign them, unless a task
  explicitly says a decision is open.
