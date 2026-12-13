# DevFlow - Project & Issue Management Platform

DevFlow is a full-stack project and issue management application for software teams.
It covers organizations, teams, projects, issues, comments, sprints, a Kanban board,
real-time updates, notifications, and file attachments in one workspace.

It is built with **ASP.NET Core (.NET 10)** and **Angular 20**, following Clean
Architecture, and deployed entirely on free-tier services. A separate legacy
MVC/Razor admin module demonstrates older enterprise web technologies.

| Frontend | Backend | Data & services |
| --- | --- | --- |
| Angular 20, TypeScript, RxJS | ASP.NET Core Web API, SignalR, MediatR, FluentValidation, Serilog | PostgreSQL (Neon in production), EF Core + Npgsql |
| Standalone components, lazy routes, light/dark themes | ASP.NET Core Identity, JWT access tokens + rotating refresh cookies | Redis/Upstash cache with in-memory fallback |
| `@microsoft/signalr` client | Swagger/OpenAPI (Development only) | Supabase Storage (S3-compatible) or local disk · SMTP email · GitHub API |

**Start here:** [Quick start](#quick-start) · [Documentation](docs/index.md) ·
[Free-tier deployment runbook](docs/runbooks/free-deployment.md) ·
[Contributing](CONTRIBUTING.md)

---

## Table of contents

- [Features](#features)
- [Technology stack](#technology-stack)
- [Architecture](#architecture)
- [Repository layout](#repository-layout)
- [Roles and permissions](#roles-and-permissions)
- [Issue workflow](#issue-workflow)
- [Quick start](#quick-start)
- [Run from source](#run-from-source)
- [Configuration](#configuration)
- [Deployment (free tier)](#deployment-free-tier)
- [Testing](#testing)
- [API](#api)
- [Project status and roadmap](#project-status-and-roadmap)
- [Contributing](#contributing)
- [License](#license)

---

# Features

- **Authentication and sessions** - registration and login with ASP.NET Core Identity;
  short-lived JWT access tokens (15 minutes by default, kept in memory by the SPA) and
  rotating, hashed refresh tokens in an `HttpOnly` cookie. Accounts lock for 15 minutes
  after five failed sign-in attempts.
- **Organizations and teams** - multi-tenant workspaces with members and roles.
- **Projects** - search, status filtering, sorting and pagination; member and team
  assignment; an optional linked GitHub repository with a live summary.
- **Issues** - Tasks, Bugs and Stories with priority, assignee, due date (via the API),
  sprint membership, comments, attachments and per-field change history. Issue numbers
  are sequential per project (`WEB-42`) and allocated safely under concurrency.
- **Kanban board and sprints** - drag-and-drop status changes, sprint planning,
  backlog assignment, start/complete lifecycle (at most one active sprint per project).
- **Real-time collaboration** - SignalR events for issue create/update/delete, comments
  and notifications; the header shows connection status and auto-reconnects.
- **Notifications and email** - in-app notifications are persisted, pushed in real time,
  and queued for SMTP delivery in the background (no-op when SMTP is not configured).
- **Attachments** - private files stored in Supabase Storage via its S3-compatible API,
  or on local disk in development. Allow-listed types only, 25 MB maximum, served
  through the API to project members.
- **Dashboard and themes** - workspace overview (active projects, organizations, unread
  notifications, recent activity) and accessible light/dark themes that follow the OS
  preference, can be toggled in the header, and persist in `localStorage`.
- **Admin portal** - a separate ASP.NET Core MVC/Razor module (jQuery + AJAX) restricted
  to the global `Admin` role, with platform counts and recent audit activity.
- **Audit logging** - mutating requests are recorded asynchronously with user, path,
  status code, IP, user agent and trace ID.

---

# Roles and permissions

Authorization is enforced by the backend; the Angular UI only mirrors it for display.
See [`docs/user-roles.md`](docs/user-roles.md) for the full model.

| Level | Roles | Notes |
| --- | --- | --- |
| Global (Identity) | `Admin`, `Manager`, `Developer` | Seeded on startup. Only `Admin` can open the Admin portal. |
| Organization member | `Owner`, `Admin`, `Member` | Only the owner manages members, assigns the `Owner` role, or deletes the organization. |
| Team member | `Lead`, `Developer`, `Viewer` | Team members must already belong to the organization. |
| Project member | `Manager`, `Developer`, `Viewer` | Organization owners/admins act as project Managers even without membership. |

## Issue workflow

`Backlog -> To Do -> In Progress -> In Review -> Done`, plus `Cancelled`.
Every tracked field change is written to the issue history.

---

# Technology stack

| Area | Choices |
| --- | --- |
| Frontend | Angular 20 (standalone components), TypeScript, Angular Router, Reactive Forms, RxJS, `@microsoft/signalr`, native HTML5 drag-and-drop, plain CSS design tokens |
| Backend | ASP.NET Core Web API (.NET 10), MediatR, FluentValidation, Serilog, SignalR, Swagger/OpenAPI (Development only) |
| Identity | ASP.NET Core Identity (`ApplicationUser : IdentityUser<Guid>`), JWT bearer, rotating refresh-token cookies |
| Database | PostgreSQL via EF Core + Npgsql (Neon in production, local Postgres in Docker) |
| Cache | Redis via `StackExchangeRedis` (Upstash `rediss://` in production) or distributed in-memory cache |
| Storage | Supabase Storage via the S3-compatible API (`AWSSDK.S3`), local-disk fallback for development |
| Email / GitHub | MailKit SMTP behind a bounded background queue · GitHub REST API with standard resilience handler |
| Tests | xUnit + Moq (backend unit), ASP.NET Core integration tests, Vitest via Angular's test builder (frontend) |
| DevOps | Docker + Docker Compose, GitHub Actions CI, Render Blueprint (`render.yaml`), Vercel (`vercel.json`) |
| Legacy admin | ASP.NET Core MVC, Razor Views, jQuery, AJAX |

---

# Architecture

DevFlow follows Clean Architecture: dependencies point inward, and the API layer
stays thin. See [`docs/architecture.md`](docs/architecture.md) for details.

```text
Angular 20 SPA (Vercel, or nginx in Docker Compose)
        |  HTTPS / REST + SignalR (/hubs/issues, ?access_token=...)
        v
DevFlow.API  - controllers, IssueHub, middleware, rate limiting, CORS, Swagger (dev)
        |
        v
DevFlow.Application - MediatR commands, management services, authorization, DTOs
        ^               (depends only on Domain)
DevFlow.Domain - entities & enums (no EF Core, no HTTP)
        ^
DevFlow.Infrastructure - EF Core/Postgres - Identity/JWT - Redis/in-memory cache
                         S3 (Supabase) or local disk - SMTP queue - GitHub - audit queue

DevFlow.Admin (separate MVC app) reads the same database via Infrastructure
```

# Repository layout

```text
DevFlow/
|-- backend/
|   |-- src/
|   |   |-- DevFlow.Domain/          entities & enums
|   |   |-- DevFlow.Application/     use cases, services, authorization
|   |   |-- DevFlow.Infrastructure/  EF Core, Identity, storage, email, GitHub
|   |   |-- DevFlow.API/             REST API + SignalR hub
|   |   `-- DevFlow.Admin/           legacy MVC admin portal
|   |-- tests/
|   |   |-- DevFlow.UnitTests/
|   |   `-- DevFlow.IntegrationTests/
|   |-- DevFlow.slnx
|   |-- Dockerfile                   API (also used with PROJECT=DevFlow.Admin)
|   `-- Dockerfile.admin             Admin image for Render
|-- frontend/                        Angular 20 SPA (nginx for local Docker)
|-- docs/                            see docs/index.md
|-- .github/workflows/ci.yml         CI: backend + frontend + docker builds
|-- docker-compose.yml               local demo stack
|-- render.yaml / vercel.json        free-tier deployment descriptors
|-- .env.example                     local stack variables (copy to .env)
|-- LICENSE / CONTRIBUTING.md / Dev_Roadmap.md
`-- README.md
```

---

# Quick start

**Prerequisites:** Docker Desktop (with Compose v2). For running from source you also
need the .NET 10 SDK and Node.js 22 — see [Run from source](#run-from-source).

```bash
cp .env.example .env        # fill in every value; the JWT secret must be ≥ 32 characters
docker compose up -d --build
```

Then open:

| What | URL |
| --- | --- |
| Web app | http://localhost:4200 (`DEVFLOW_WEB_PORT` to override) |
| API health | http://localhost:8080/health |
| API readiness (checks the DB) | http://localhost:8080/health/ready |
| Admin portal (global `Admin` role only) | http://localhost:8081 |
| Swagger (only when `ASPNETCORE_ENVIRONMENT=Development`) | http://localhost:8080/swagger |

The stack starts `db` → one-shot `migrate` (EF migrations + seeding) → `api`/`admin` →
`frontend`. The API does not migrate on boot by default, which keeps multi-replica
deploys safe. Stop it with `docker compose down` (`-v` also deletes the local
PostgreSQL volume and uploaded files).

With `DEVFLOW_SEED_DEMO_DATA=true` the seeder (`DatabaseInitializer`) creates demo
users, the **Acme Software** organization, the **Platform** team, the **DevFlow Web**
project, an active **Sprint 1** and six issues. Seeding is skipped once the demo admin
exists; keep it `false` outside local demos. Demo credentials are documented only in
the (git-ignored) local `HOW_TO_RUN.md` guide — never commit them here.

# Run from source

```bash
# 1 — infrastructure only (Postgres; add --profile redis for Redis)
docker compose up -d db
docker compose --profile redis up -d redis

# 2 — configure secrets OUTSIDE the repo, in backend/src/DevFlow.API
cd backend/src/DevFlow.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=DevFlowDb;Username=postgres;Password=<DEVFLOW_PG_PASSWORD>"
dotnet user-secrets set "JwtSettings:Secret" "<at least 32 random characters>"
dotnet user-secrets set "Database:ApplyMigrations" "true"
dotnet user-secrets set "Seed:DemoData" "true"
# optional: dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379,password=<...>"

# 3 — run the API on http://localhost:8080 (Swagger at /swagger)
dotnet run --project backend/src/DevFlow.API --launch-profile http

# 4 — in another terminal, run the frontend (dev server proxies /api and /hubs to :8080)
cd frontend
npm ci
npm start          # http://localhost:4200
```

Local-disk storage is the default (`Storage__LocalPath`, or `./data/attachments`);
set the `STORAGE_*` variables to use Supabase S3 instead. To migrate without starting
the web server — as the Compose `migrate` service does — run
`dotnet run --project src/DevFlow.API -- --migrate`.

---
# Configuration

Configuration follows ASP.NET Core conventions: `appsettings.json` provides safe
defaults, while secrets come from user-secrets locally or from the hosting
platform in production. Never commit real values.

| Variable | Purpose | Notes |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | Neon pooled endpoint in production; direct endpoint for migrations |
| `ConnectionStrings__Redis` / `REDIS_CONNECTION_STRING` | Redis cache | `REDIS_CONNECTION_STRING` (Upstash `rediss://…`) wins; unset = in-memory cache |
| `JwtSettings__Secret` | JWT signing key | Must be at least 32 UTF-8 bytes — the API refuses to start otherwise |
| `JwtSettings__Issuer` / `JwtSettings__Audience` | Token validation | Defaults: `DevFlow` / `DevFlow` |
| `JwtSettings__ExpirationInMinutes` | Access-token lifetime | Default 15 |
| `JwtSettings__RefreshTokenExpirationInDays` | Refresh-token lifetime | Default 7 |
| `Database__ApplyMigrations` (or `RUN_MIGRATIONS`) | Migrate on startup | Prefer the one-shot `--migrate` job (see below) |
| `Seed__DemoData` | Seed demo users/data | Local demos only; keep `false` in production |
| `HttpsRedirection__Enabled` | HTTPS redirection | `false` in containers (TLS terminated by the platform) |
| `ForwardedHeaders__Enabled` | Trust `X-Forwarded-For/-Proto` | Enable only behind a trusted proxy/load balancer |
| `RateLimiting__PermitLimitPerMinute` | Global rate limit | Default 100 per user/IP per minute |
| `RateLimiting__AuthPermitLimitPerMinute` | Login/register rate limit | Default 10 per IP per minute |
| `CORS_ALLOWED_ORIGINS` | Allowed browser origins | Comma-separated; wins over `Cors:AllowedOrigins` |
| `Cookies__CrossSite` | Cross-site refresh cookie | `true` for Vercel → Render (`SameSite=None; Secure` + CSRF header) |
| `Storage__*` / `STORAGE_*` | Attachment storage | Set endpoint/keys/bucket/region for Supabase S3; empty endpoint = local disk |
| `EmailSettings__*` | SMTP delivery | Empty host = emails are logged and skipped |
| `GitHub__Token` | GitHub API token | Optional; enables higher rate limits for repository summaries |

For the Docker Compose stack, copy `.env.example` to `.env` and set
`DEVFLOW_PG_PASSWORD`, `DEVFLOW_REDIS_PASSWORD`, `DEVFLOW_JWT_SECRET`,
`DEVFLOW_SEED_DEMO_DATA`, optional `DEVFLOW_*_PORT` overrides, and the optional
`STORAGE_*` values. Full tables live in
[`docs/runbooks/free-deployment.md`](docs/runbooks/free-deployment.md).

---

# Deployment (free tier)

Production targets $0/month. The descriptors are committed; provisioning and
verification are tracked as Phase 18 in [`Dev_Roadmap.md`](Dev_Roadmap.md).

```text
Angular frontend (Vercel)
        │  HTTPS / REST + SignalR (?access_token=…)
        ▼
ASP.NET Core API + Admin (Render Docker web services, $PORT)
        │
        ├── Neon PostgreSQL (pooled at runtime, direct for migrations)
        ├── Supabase Storage — private bucket devflow-attachments
        └── Upstash Redis (optional; in-memory fallback otherwise)
```

- **Vercel** — `vercel.json` runs `npm ci && npm run build:vercel` and publishes
  `dist/devflow/browser` with SPA rewrites. `API_BASE_URL` is a *build-time*
  variable stamped into `assets/runtime-config.js`; changing it needs a redeploy.
- **Render** — `render.yaml` defines the `devflow-api` and `devflow-admin` Docker
  services. `/health` is DB-free liveness; `/health/ready` checks the database.
- **Migrations** — apply from a workstation with the Neon *direct* endpoint
  (`dotnet ef database update …`); do not run migrations from every replica.
- **Caveats** — free services spin down when idle (cold starts), and there is no
  SignalR backplane, so run a single API instance unless one is added.

See the [runbook](docs/runbooks/free-deployment.md) for deploy order, variables,
rollback, and the [cross-origin checklist](docs/runbooks/cross-origin-manual-checks.md).

---

# Testing

```bash
# Backend (unit + integration; integration tests need no database)
dotnet test backend/DevFlow.slnx

# Frontend
dotnet format backend/DevFlow.slnx --verify-no-changes --exclude backend/src/DevFlow.Infrastructure/Persistence/Migrations
cd frontend && npm ci && npm run typecheck && npm test && npm run build
```

Backend unit tests cover auth handlers, guards/sanitisation, storage and
connection-string parsing. Integration tests exercise the HTTP endpoints
(auth/refresh rotation and lockout, organizations/teams, projects, issues,
sprints, attachments/GitHub, permissions and concurrency). Frontend specs cover
the app shell/theme toggle, auth and credentials interceptors, core utilities,
the dashboard and the Kanban board (including optimistic move rollback).

CI (`.github/workflows/ci.yml`) runs on pushes to `main` and pull requests:
backend format/build/test with coverage, vulnerable-package and pending-EF-model
checks; frontend audit/typecheck/test/build; and Docker image builds. Deployment
itself is manual via the Render/Vercel dashboards.

---

# API

The full endpoint catalogue, auth model and SignalR events are documented in
[`docs/api.md`](docs/api.md). In short:

- Swagger/OpenAPI at `/swagger` when running in Development; `/health` (liveness)
  and `/health/ready` (database readiness) in every environment.
- Access tokens are short-lived JWTs returned in the response body and kept in
  memory by the SPA. Refresh tokens are opaque, stored hashed, rotated on every
  use, and sent as the `devflow_refresh` cookie (`HttpOnly`, `Path=/api/auth`;
  `SameSite=Strict`, or `None; Secure` with `Cookies__CrossSite=true`, when the
  SPA is hosted cross-site — cookie-authenticated calls then also require the
  `X-DevFlow-Client` header).
- Errors use RFC 9457 Problem Details (`application/problem+json`) with a
  `traceId`; rate-limit rejections return `429` Problem Details as well.
- Realtime: hub `/hubs/issues` (`?access_token=…`), events `issueCreated`,
  `issueUpdated`, `issueDeleted`, `commentAdded`, `commentDeleted` and
  `notificationCreated`, grouped per project (membership required to join).

---

# Project status and roadmap

**Status:** functional MVP under active hardening. The free-tier deployment is
prepared (`render.yaml`, `vercel.json`, runbooks) and Phase 18 provisioning/
verification remains open.

Implemented: authentication and authorization, organizations/teams/projects,
issues/comments/history, sprints and Kanban, SignalR realtime, Supabase
Storage, SMTP email, GitHub summaries, caching, rate limiting, audit logging,
backend and frontend tests, Docker/Compose, GitHub Actions CI, light/dark
themes, and the MVC legacy admin module.

Remaining work is tracked in [`Dev_Roadmap.md`](Dev_Roadmap.md) — notably
query-performance benchmarking, broader test coverage, and verifying the
production deployment. Future ideas include OAuth/SSO sign-in, webhooks,
custom workflows, advanced analytics (velocity/burndown), project templates,
and Kubernetes deployment.

---

# Contributing

See [`CONTRIBUTING.md`](CONTRIBUTING.md). In short: open an issue, branch as
`feature/<short-desc>` or `fix/<short-desc>`, keep Clean Architecture layering,
include tests, and run the backend/frontend checks above before opening a PR.
Conventional commits are used (e.g. `feat: …`, `fix: …`, `docs: …`).

---

# License

MIT — see [`LICENSE`](LICENSE). Built by Nagbhushan Pai as a production-style
.NET + Angular reference implementation, inspired by tools such as Jira and
GitHub Projects.