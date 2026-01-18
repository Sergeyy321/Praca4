# Requirements check — WebApplication1

This document maps the requested system requirements to the current repository and lists created scaffolds.

## Summary of requested features

- User management (registration, login, roles, permissions)
- Resource management (CRUD for assets)
- Real-time synchronization across distributed services
- Three modules: API Backend, Sync Module, UI (WPF or ASP.NET Core)
- DB with EF Core, JWT auth, SignalR/gRPC, message queue, tests, CI, docs

## What exists now

- `WebApplication1` — an ASP.NET Core MVC app (UI + basic controllers/views)
- Solution file: `WebApplication1.sln`

## Actions performed by assistant

- Added `.gitignore` at repository root
- Created project scaffolds:
  - `ApiBackend` (ASP.NET Core Web API)
  - `SyncModule` (Class Library)
- Added these projects to the solution (see repo)
- Installed essential NuGet packages to start implementing core features

## Missing / next implementation steps

- Implement EF Core models, DbContext and migrations in `ApiBackend`
- Implement controllers for Users and Resources (CRUD)
- Implement JWT authentication and role-based authorization
- Implement SignalR/gRPC endpoints and Sync logic in `SyncModule` and integrate with `ApiBackend`
- Add message queue integration (RabbitMQ) and conflict resolution
- Move or share UI: either build a separate Blazor/WPF UI project or adapt existing `WebApplication1` as the frontend
- Add unit and integration tests (xUnit, Playwright/Selenium for UI)
- Add CI workflow (GitHub Actions) to build and run tests

## Where to go from here

Pick one of the next steps for me to implement now:

- Scaffold `ApiBackend` controllers, EF models and migration
- Implement JWT auth and user registration/login
- Implement basic SignalR hub and client integration in `SyncModule`
- Create a Blazor UI project and connect to `ApiBackend`
- Create CI pipeline and EditorConfig/StyleCop
