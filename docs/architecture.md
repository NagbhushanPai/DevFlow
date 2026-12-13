# DevFlow — Architecture Overview

## 1. Overview

DevFlow follows Clean Architecture principles to separate business logic, application use cases, infrastructure concerns, and API delivery.

The backend consists of four primary projects:

* DevFlow.Domain
* DevFlow.Application
* DevFlow.Infrastructure
* DevFlow.API

Additional applications include:

* Angular 20 frontend (standalone components, lazy-loaded routes).
* `DevFlow.Admin` — ASP.NET Core MVC legacy administration module (Razor, jQuery, AJAX).
* Unit test project (`backend/tests/DevFlow.UnitTests`).
* Integration test project (`backend/tests/DevFlow.IntegrationTests`).

---

## 2. High-Level Architecture

```text
Angular Frontend
       |
       | HTTPS / REST / SignalR
       |
       v
DevFlow.API
       |
       v
DevFlow.Application
       |
       v
DevFlow.Domain

DevFlow.Infrastructure
       |
       +---- PostgreSQL (Neon)
       |
       +---- Redis
       |
       +---- Supabase Storage (S3-compatible API)
       |
       +---- Email Service
       |
       +---- GitHub API
```

---

## 3. Dependency Rule

Dependencies must point toward the core business logic.

The intended project dependencies are:

```text
DevFlow.Domain
    ^
    |
DevFlow.Application
    ^
    |
DevFlow.Infrastructure
    ^
    |
DevFlow.API
```

More accurately:

* Domain depends on no other DevFlow project.
* Application depends on Domain.
* Infrastructure depends on Application and Domain.
* API depends on Application and Infrastructure.

Business logic must not depend directly on databases, external APIs, or UI frameworks.

---

## 4. DevFlow.Domain

The Domain project contains core business concepts.

Responsibilities include:

* Entities.
* Value objects.
* Domain enums.
* Domain exceptions.
* Domain rules.
* Domain events where required.

Entities (all in `DevFlow.Domain/Entities`, `Guid` keys, `CreatedAtUtc`):

* Organization, OrganizationMember, Team, TeamMember.
* Project, ProjectMember, ProjectTeam, Sprint.
* Issue, Comment, IssueHistory, Attachment.
* Label, IssueLabel, IssueLink (persisted; no API/UI yet), Notification,
  RefreshToken, AuditLog.
* `ApplicationUser : IdentityUser<Guid>` lives in Infrastructure (Identity).

The Domain project must not contain:

* Entity Framework Core configuration.
* SQL queries.
* Controllers.
* HTTP-specific logic.
* Angular code.
* External service implementations.

---

## 5. DevFlow.Application

The Application project contains application use cases and orchestration logic.

Responsibilities include:

* Commands.
* Queries.
* DTOs.
* Interfaces.
* Validation.
* Authorization abstractions.
* Application services.
* Use-case orchestration.

The Application project defines abstractions required from external infrastructure.

Examples include:

* Application database context abstraction.
* Email service abstraction.
* File storage abstraction.
* Cache abstraction.
* Current user abstraction.

Infrastructure implementations shall depend on these abstractions.

---

## 6. DevFlow.Infrastructure

The Infrastructure project implements technical and external service concerns.

Responsibilities include:

* Entity Framework Core.
* PostgreSQL (Neon).
* Database migrations.
* Repository implementations where required.
* Identity and authentication infrastructure.
* Redis.
* Supabase Storage via its S3-compatible API.
* Email services.
* GitHub API integration.
* External service resilience.

Infrastructure shall implement interfaces defined by the Application layer.

---

## 7. DevFlow.API

The API project is the primary backend entry point.

Responsibilities include:

* API controllers or endpoints.
* HTTP request handling.
* HTTP response handling.
* Dependency injection configuration.
* Authentication middleware.
* Authorization configuration.
* Exception handling middleware.
* Swagger/OpenAPI.
* Health checks.
* Logging configuration.
* Rate limiting.
* SignalR hubs.

The API layer should remain thin.

Business logic must be delegated to the Application and Domain layers.

---

## 8. Angular Frontend

The Angular application provides the primary user interface.

Responsibilities include:

* Authentication UI.
* Dashboard.
* Organization management.
* Team management.
* Project management.
* Issue management.
* Kanban board.
* Sprint management.
* Notifications.
* API communication (same-origin `/api` locally; `API_BASE_URL` runtime config
  in production/Vercel).
* Client-side route guards.
* Client-side error handling.
* Accessible light/dark themes (`:root[data-theme]` CSS variables, OS preference
  first, toggle persisted to `localStorage` key `devflow-theme`).

The Angular frontend communicates with DevFlow.API. Routes: `/login`,
`/register`, `/dashboard`, `/organizations[/:id]`, `/projects`,
`/projects/:id/{issues,issues/:issueId,board,sprints,settings}`.

---

## 9. Legacy Administration Module

The legacy administration module demonstrates maintenance and development using older enterprise web technologies.

Technologies include:

* ASP.NET Core MVC.
* Razor Views.
* jQuery.
* AJAX.

Responsibilities include:

* User administration.
* Organization monitoring.
* Administrative reports.
* System activity views.

---

## 10. Data Storage

PostgreSQL is the primary relational database (Neon in production, local
Postgres via Docker Compose for development). Entity Framework Core (Npgsql)
handles access, Fluent-API mapping, migrations, queries and transactions.
Timestamps are stored as UTC `DateTime` (`CreatedAtUtc`/`UpdatedAtUtc` on
`BaseEntity`); persisted enums are stored as strings (max 50).

Caching uses `ICacheService` over Redis (`ConnectionStrings:Redis` or Upstash
`REDIS_CONNECTION_STRING`) with a distributed in-memory fallback when neither is
set. There is no SignalR backplane, so a single API instance is assumed.
Attachments use Supabase Storage via its S3-compatible API when `STORAGE_*` is
configured, otherwise local disk (development only — not durable on Render).

---

## 11. Authentication and Authorization

Implemented with ASP.NET Core Identity:

* Passwords: Identity hashing; min 8 chars, digit/lower/upper/non-alphanumeric;
  unique emails; lockout after 5 failures for 15 minutes.
* Access tokens: short-lived JWTs (15 min default) returned in the response body
  and kept in memory by the SPA; SignalR accepts `?access_token=` on `/hubs/*`.
* Refresh tokens: opaque, stored hashed (`RefreshToken.TokenHash`), sent as the
  `devflow_refresh` HttpOnly cookie scoped to `/api/auth`, rotated on every use;
  replaying a rotated token revokes the user's sessions. In cross-site mode
  (`Cookies:CrossSite=true`, e.g. Vercel → Render) the cookie is
  `SameSite=None; Secure` and cookie-authenticated calls require the
  `X-DevFlow-Client: devflow-web` header as CSRF defence.
* Rate limiting: global fixed window per user/IP (default 100/min) and a stricter
  per-IP policy for credential endpoints (default 10/min), returning 429.

Authorization is layered — global Identity roles (`Admin`/`Manager`/`Developer`),
organization roles (`Owner`/`Admin`/`Member`), team roles
(`Lead`/`Developer`/`Viewer`) and project roles (`Manager`/`Developer`/`Viewer`),
with organization owners/admins treated as project Managers. See
[`user-roles.md`](user-roles.md). Backend checks are authoritative.

---

## 12. Error Handling

The backend shall use centralized exception handling.

Errors shall be converted into consistent API responses.

The application should distinguish between:

* Validation errors.
* Authentication errors.
* Authorization errors.
* Resource-not-found errors.
* Business rule violations.
* Conflict errors.
* Unexpected server errors.

Sensitive implementation information shall not be exposed to API clients.

---

## 13. Logging and Observability

The application shall use structured logging.

Logging should capture:

* Application startup.
* Important application operations.
* Authentication failures.
* Authorization failures where appropriate.
* Unexpected exceptions.
* External integration failures.

Health checks: `/health` is DB-free liveness; `/health/ready` runs the
`ApplicationDbContext` check (tagged `ready`). In production, structured
Serilog logs ship to the host platform (Render); no external telemetry service
is required. Mutating requests are also written to the `AuditLogs` table via a
background queue.

---

## 14. Testing Architecture

### Unit Tests

Unit tests shall focus on:

* Domain rules.
* Application business logic.
* Validation.
* Important use cases.

### Integration Tests

Integration tests shall focus on:

* API endpoints.
* Authentication.
* Authorization.
* Database operations.
* Critical application workflows.

### Frontend Tests

Frontend tests shall focus on important Angular services, components, and user interactions.

---

## 15. Deployment Architecture

Production runs on free tiers (see [`runbooks/free-deployment.md`](runbooks/free-deployment.md)):

* Docker + Docker Compose for local development.
* GitHub Actions CI (`.github/workflows/ci.yml`): backend format/build/test,
  vulnerable-package and pending-EF-model checks; frontend audit/typecheck/test/
  build; Docker image builds. **CI only — deployment is manual.**
* Vercel (static Angular frontend) → Render (`devflow-api` + `devflow-admin`
  Docker services from `render.yaml`) → Neon PostgreSQL, Supabase Storage
  (S3-compatible) and optional Upstash Redis.
* Structured Serilog logs shipped to the host platform (Render); `/health`
  liveness (DB-free) and `/health/ready` database readiness.

---

## 16. Architectural Principles

Development shall follow these principles:

* Clean Architecture.
* SOLID principles.
* Dependency inversion.
* Separation of concerns.
* Explicit authorization.
* API consistency.
* Testability.
* Maintainability.
* Observability.
* Secure-by-default development.

Architectural complexity should only be introduced when it solves a concrete project requirement.
