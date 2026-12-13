# Development Roadmap

> Phases 1–17 are complete. Phase 18 (free-tier deployment provisioning and
> verification) is the only open phase — see
> [`docs/runbooks/free-deployment.md`](docs/runbooks/free-deployment.md).

## Phase 1 — Requirements and Planning

- [x] Define requirements
- [x] Define user roles
- [x] Create user stories
- [x] Finalize MVP
- [x] Create GitHub repository
- [x] Create initial documentation

## Phase 2 — Database Design

- [x] Define entities
- [x] Define entity relationships
- [x] Create ER diagram
- [x] Define database constraints
- [x] Plan indexes

## Phase 3 — Backend Foundation

- [x] Create ASP.NET Core solution
- [x] Configure Clean Architecture
- [x] Configure Entity Framework Core
- [x] Configure PostgreSQL (Neon)
- [x] Add Swagger
- [x] Add global exception handling
- [x] Add structured logging
- [x] Add health checks

## Phase 4 — Authentication

- [x] User registration
- [x] User login
- [x] Password hashing
- [x] JWT authentication
- [x] Role-based authorization
- [x] Authentication testing

## Phase 5 — Organizations and Teams

- [x] Organization CRUD
- [x] Organization membership
- [x] Team CRUD
- [x] Team membership
- [x] Authorization policies

## Phase 6 — Project Management

- [x] Project CRUD
- [x] Project membership
- [x] Team assignment
- [x] Search
- [x] Filtering
- [x] Sorting
- [x] Pagination

## Phase 7 — Issue Management

**Status: Complete.**

- [x] Issue CRUD
- [x] Issue assignment
- [x] Issue statuses
- [x] Issue priorities
- [x] Comments
- [x] Activity history
- [x] Search
- [x] Filtering
- [x] Pagination
- [x] Integration tests

## Phase 8 — Angular Foundation

- **Status: Complete.**

- [x] Create Angular application
- [x] Configure routing
- [x] Authentication service
- [x] JWT interceptor
- [x] Route guards
- [x] Global error handling

## Phase 9 — Core Angular UI

- **Status: Complete.**

- [x] Dashboard
- [x] Organizations
- [x] Teams
- [x] Projects
- [x] Issues
- [x] Comments
- [x] Activity history

## Phase 10 — Kanban Board

- **Status: Complete.**

- [x] Kanban columns
- [x] Issue cards
- [x] Drag and drop
- [x] Status updates
- [x] Filters

## Phase 11 — Sprint Management

- **Status: Complete.**

- [x] Sprint CRUD
- [x] Sprint backlog
- [x] Start sprint
- [x] Complete sprint
- [x] Sprint history

## Phase 12 — Real-Time Features

- **Status: Complete.**

- [x] Configure SignalR
- [x] Real-time issue updates
- [x] Real-time comments
- [x] Notifications

## Phase 13 — Integrations

- **Status: Complete.**

- [x] S3-compatible object storage (Supabase Storage; local-disk fallback)
- [x] Email integration
- [x] GitHub integration
- [x] Failure handling
- [x] Retry mechanisms

## Phase 14 — Performance

- [x] Redis caching (in-memory fallback)
- [x] Database indexing
- [ ] Query optimization — benchmarking still open (indexes/projections shipped)
- [x] Rate limiting
- [x] Audit logging
- [x] Accessible light/dark themes (frontend)

## Phase 15 — Legacy Admin Module

- [x] ASP.NET Core MVC project
- [x] Razor Views
- [x] jQuery
- [x] AJAX
- [x] Administrative reports

## Phase 16 — Testing

- [x] Unit tests
- [x] Integration tests
- [x] Authorization tests
- [x] Frontend tests
- [x] Automated test execution

## Phase 17 — DevOps

- [x] Docker
- [x] Docker Compose
- [x] GitHub Actions (CI only; deployment is manual)
- [x] Automated builds
- [x] Automated testing
- [ ] Automated deployment (manual by design for now)

## Phase 18 — Free-Tier Deployment

Prepared (`render.yaml`, `vercel.json`, runbooks); provisioning/verification open:

- [ ] Deploy frontend (Vercel)
- [ ] Deploy backend (Render API + Admin)
- [ ] Deploy database (Neon PostgreSQL)
- [ ] Configure Supabase Storage
- [ ] Configure Upstash Redis (optional; in-memory fallback otherwise)
- [ ] Configure health monitoring (`/health`, `/health/ready`)
- [ ] Verify production deployment and cross-origin checks
