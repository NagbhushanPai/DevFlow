
# DevFlow — MVP Scope

> **Status (historical):** the MVP below shipped in Phases 1–9; the previously
> post-MVP items (Kanban, sprints, SignalR, storage, email/GitHub, Redis,
> legacy admin, CI/Docker) are now implemented. Production deployment is
> Phase 18 — see [`../Dev_Roadmap.md`](../Dev_Roadmap.md).

## 1. Purpose

The purpose of the DevFlow MVP is to deliver a functional project and issue management application demonstrating the application's core business value.

The MVP shall prioritize:

* Authentication.
* Authorization.
* Organization management.
* Team management.
* Project management.
* Issue management.
* Basic collaboration.
* Functional Angular user interface.
* Automated testing.

---

## 2. MVP Features

### 2.1 Authentication and Authorization

Included:

* User registration.
* User login.
* Secure password hashing.
* JWT authentication.
* Role-based authorization.
* Policy-based authorization for protected resources.

---

### 2.2 Organization Management

Included:

* Create organization.
* View organization.
* Update organization.
* Organization membership.
* Organization roles.

---

### 2.3 Team Management

Included:

* Create teams.
* View teams.
* Update teams.
* Team membership management.

---

### 2.4 Project Management

Included:

* Create projects.
* View projects.
* Update projects.
* Archive projects.
* Project membership.
* Team assignment.
* Search.
* Filtering.
* Sorting.
* Pagination.

---

### 2.5 Issue Management

Included:

* Create issues.
* View issues.
* Update issues.
* Issue assignment.
* Issue statuses.
* Issue priorities.
* Comments.
* Activity history.
* Search.
* Filtering.
* Sorting.
* Pagination.

---

### 2.6 Angular Application

Included:

* Authentication pages.
* Application layout.
* Dashboard.
* Organization pages.
* Team pages.
* Project pages.
* Issue pages.
* Comments.
* Activity history.
* Route guards.
* JWT interceptor.
* Global error handling.

---

### 2.7 Testing

Included:

* Unit tests for important business logic.
* Integration tests for critical API workflows.
* Authentication tests.
* Authorization tests.

---

## 3. Features Excluded from MVP (now implemented except deployment)

The following were developed after MVP completion and are implemented today,
except production deployment provisioning/verification (Phase 18):

* Kanban drag-and-drop.
* Sprint management.
* SignalR.
* Real-time notifications.
* S3-compatible object storage (Supabase Storage; local-disk fallback).
* Email integration (SMTP, background queue).
* GitHub integration (repository link + summary).
* Redis caching (with in-memory fallback).
* Advanced performance optimization (indexes, DTO projections, pagination, caching).
* Legacy administration module (MVC/Razor/jQuery/AJAX).
* CI (GitHub Actions; deployment remains manual).
* ~~Cloud production deployment~~ — prepared (`render.yaml`, `vercel.json`,
  runbooks), not yet provisioned/verified.

---

## 4. MVP Completion Criteria

The MVP shall be considered complete when:

* Users can register and log in.
* Authentication is secured using JWT.
* Backend authorization rules are enforced.
* Users can create and manage organizations.
* Organization membership works correctly.
* Users can create and manage teams.
* Team membership works correctly.
* Users can create and manage projects.
* Project membership works correctly.
* Users can create and manage issues.
* Issues can be assigned to users.
* Issue status and priority can be changed.
* Users can add comments.
* Issue activity history is recorded.
* Search, filtering, sorting, and pagination work.
* Core Angular pages communicate successfully with the backend.
* Important business logic has unit tests.
* Critical API workflows have integration tests.
* The application can run locally without manual database configuration beyond documented setup steps.

---

## 5. MVP Success Criteria

The MVP should demonstrate:

* Clean Architecture.
* REST API design.
* Entity Framework Core usage.
* Relational database design.
* Secure authentication.
* Role-based and policy-based authorization.
* Angular development.
* Error handling.
* Structured logging.
* Automated testing.
* Maintainable project structure.

---

## 6. Post-MVP Development (implemented; deployment pending)

Items 1–9 are implemented. Remaining: item 10, cloud production deployment —
see [`runbooks/free-deployment.md`](runbooks/free-deployment.md) and Phase 18 in
[`../Dev_Roadmap.md`](../Dev_Roadmap.md).
