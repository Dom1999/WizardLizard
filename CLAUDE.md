# LizardWizard

<!--
Guidance for AI assistants working in this repo. Loaded at the start of every session.
Keep it under a page: short, specific, and only what an assistant can't work out from the code.
The HTML comments are prompts for you; delete each one as you fill its section in.
-->

## What this is

Offline-first feeding tracker for leopard geckos: log feeder insects, quantities
and supplements per day, shown on a day/week/month calendar.
Phase 1 = .NET MAUI app (Android primary, Windows for dev). Phase 2 = optional
self-hosted server (REST API, sync/backup, local AI care assistant).

## Project layout

- `src/LizardWizard.Shared/` — plain net10.0 library: domain models, business
  logic, interfaces. NO MAUI references (the Phase 2 server will reuse it).
- `src/LizardWizard.App/` — .NET MAUI UI: pages, view models, platform code,
  storage implementation.
- `tests/` — xUnit tests for Shared (not created yet).

## Commands

- Build: `dotnet build`
- Test: `dotnet test`
- Run (Windows): `dotnet build src/LizardWizard.App -t:Run -f net10.0-windows10.0.19041.0`
- Run (Android): `dotnet build src/LizardWizard.App -t:Run -f net10.0-android`
  (emulator running or device connected)

## Architecture rules

- MVVM. Pages hold no logic; view models live in App, logic lives in Shared.
- Dependencies point one way: App → Shared, never the reverse.
- Register services in `MauiProgram.cs` and use constructor injection.
- Storage sits behind an interface in Shared (e.g. `IFeedingRepository`) so the
  Phase 2 sync can slot in without touching UI.

## Data conventions

- Local storage: SQLite (TODO: pick sqlite-net-pcl or EF Core).
- IDs are GUIDs, not auto-increment ints (needed for Phase 2 sync).
- Every entity has `CreatedAtUtc` / `UpdatedAtUtc`; deletes are soft (`IsDeleted`).
- A feeding "day" is a `DateOnly` in the user's local time; timestamps are UTC.
- Quantities are integers with an explicit insect type, no free text.

## Code style

- File-scoped namespaces, nullable enabled, async all the way (no `.Result` / `.Wait()`).

## Workflow

<!-- How you want changes made: branch naming, commit size and message style,
     when to ask before acting, what "done" means (builds, tests pass, ...). -->

- Do not commit anything and/or push any changes yourself
- Do not Modify SQL database without approval
- When updating data in "src/LizardWizard.Shared/" recomend tests to be added

## Do not

- Add MAUI or platform packages to Shared.
- Add network calls in Phase 1. The app must work fully offline.
- Change `ApplicationId` once it's set (Android treats it as a new app and the data is lost).
- Commit signing keystores or secrets.

## Current focus

Phase 1: data model + local storage, then calendar views.
Out of scope for now: server, sync, AI assistant, iOS/Mac.

## Domain notes

- Common feeders: crickets, dubia roaches, mealworms, superworms, waxworms (treat only).
- Supplements: calcium with D3, calcium without D3, multivitamin; the dusting
  schedule varies by age.
- Juveniles feed daily, adults every 2–3 days (TODO: confirm against your care guide).
