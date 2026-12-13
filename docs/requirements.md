# DevFlow - Software Requirements Specification

## 1. Introduction

DevFlow is an enterprise-style Project and Issue Management SaaS application designed for organizations, teams, managers, and developers.

The platform enables users to manage organizations, teams, projects, issues, sprints, comments, activity history, notifications, and third-party integrations.

> **Status:** this specification describes the shipped MVP (Phases 1-17 complete).
> Production deployment on free tiers is prepared and tracked as Phase 18 in
> [`../Dev_Roadmap.md`](../Dev_Roadmap.md); see
> [`runbooks/free-deployment.md`](runbooks/free-deployment.md).

The application is built using ASP.NET Core (.NET 10), Angular 20, PostgreSQL (Neon in production), Entity Framework Core, SignalR, Redis, Docker, GitHub Actions CI, and the Neon, Render, Vercel, Supabase Storage, and Upstash free-tier services.

---

## 2. Objectives

The primary objectives of DevFlow are to:

* Provide centralized project and issue management.
* Support multiple organizations and teams.
* Implement secure authentication and authorization.
* Enable issue tracking and assignment.
* Support Agile sprint management.
* Provide Kanban-based issue visualization.
* Enable real-time collaboration.
* Integrate with external services.
* Demonstrate enterprise software architecture.
* Support automated testing and deployment.

---

## 3. Functional Requirements

### 3.1 Authentication

The system shall allow users to:

* Register an account.
* Log in using email and password.
* Receive a short-lived JWT access token (15 minutes by default) after successful authentication; the SPA keeps it in memory only.
* Stay signed in across page reloads via a rotating, hashed refresh token in an `HttpOnly` cookie (`devflow_refresh`, scoped to `/api/auth`); in cross-site hosting the cookie is `SameSite=None; Secure` and calls require the `X-DevFlow-Client` header.
* Be locked out for 15 minutes after five failed sign-in attempts.
* Access resources based on assigned roles and permissions (organization and project roles).
* Securely store passwords using ASP.NET Core Identity hashing (min 8 chars with digit, lower, upper and symbol).

### 3.2 Organization Management

The system shall allow authorized users to:

* Create organizations.
* View organization details.
* Update organizations.
* Delete or deactivate organizations.
* Add users to organizations.
* Remove users from organizations.
* View organization members.

### 3.3 Team Management

The system shall allow authorized users to:

* Create teams within organizations.
* View team details.
* Update teams.
* Delete or deactivate teams.
* Add organization members to teams.
* Remove members from teams.

### 3.4 Project Management

The system shall allow authorized users to:

* Create projects.
* View project details.
* Update projects (including setting the `Archived` status).
* Delete projects.
* Assign teams to projects.
* Add members to projects.
* Link an optional GitHub repository and view its live summary.
* Search projects.
* Filter projects.
* Sort projects.
* Retrieve projects using pagination.

### 3.5 Issue Management

The system shall allow authorized users to:

* Create issues.
* View issue details.
* Update issues.
* Delete or archive issues.
* Assign issues to users.
* Set issue priorities.
* Update issue statuses.
* Add comments.
* View activity history.
* Search issues.
* Filter issues.
* Sort issues.
* Retrieve issues using pagination.

### 3.6 Kanban Board

The system shall:

* Display issues grouped by status.
* Display issues as cards.
* Support drag-and-drop operations.
* Update issue status after movement between columns.
* Support issue filtering.

### 3.7 Sprint Management

The system shall allow authorized users to:

* Create sprints.
* Update sprints.
* Delete planned sprints (active sprints cannot be deleted).
* Add issues to sprint backlogs.
* Remove issues from sprint backlogs.
* Start sprints (at most one active sprint per project).
* Complete sprints.
* View sprint history.

### 3.8 Real-Time Features

The system shall:

* Provide real-time issue updates.
* Provide real-time comments.
* Provide notifications using SignalR.
* Group connections per project (`IssueHub.JoinProject` requires project membership); tokens arrive as `?access_token=` because browsers cannot set WebSocket headers.

### 3.9 Integrations

The system shall support:

* Supabase Storage via the S3-compatible API for file attachments (local-disk fallback for development).
* Email notifications over SMTP, queued in the background with retries (no-op when SMTP is unconfigured).
* GitHub integration: link a repository (`owner`/`name`) to a project and fetch its summary via the GitHub REST API with a resilience handler.
* Retry mechanisms for failed external operations.
* Failure handling for unavailable external services.

### 3.10 Administration

The system shall provide an administrative module using ASP.NET Core MVC, Razor Views, jQuery, and AJAX.

Only users with the global `Admin` Identity role can access it. Administrators can:

* View platform counts (organizations, active projects, open issues, audit events).
* View recent audit activity (action, status code, user, IP).
* Fetch report totals as JSON via jQuery AJAX (`GET /Admin/Reports`).

---

## 4. Non-Functional Requirements

### 4.1 Security

The system shall:

* Use secure password hashing.
* Use JWT authentication.
* Implement role-based authorization.
* Implement policy-based authorization where required.
* Validate user input.
* Prevent unauthorized access to organization and project resources.
* Implement rate limiting.
* Maintain audit logs for important operations.

### 4.2 Performance

The system should:

* Use asynchronous operations for database and external service calls.
* Use pagination for large collections.
* Use appropriate database indexes.
* Optimize Entity Framework Core queries.
* Use Redis caching where appropriate.

### 4.3 Reliability

The system shall:

* Handle unexpected exceptions using centralized exception handling.
* Use structured logging.
* Implement health checks.
* Handle third-party service failures.
* Implement retries for transient failures.

### 4.4 Maintainability

The system shall:

* Follow Clean Architecture principles.
* Follow SOLID principles.
* Separate business logic from infrastructure concerns.
* Use dependency injection.
* Maintain automated tests.
* Maintain project documentation.

### 4.5 Scalability

The system should:

* Support multiple organizations.
* Support multiple teams per organization.
* Support multiple projects and users.
* Minimize application state stored on backend servers.
* Support future horizontal scaling.

### 4.6 Observability

The system shall:

* Implement structured application logging (Serilog).
* Provide health-check endpoints (`/health` DB-free liveness, `/health/ready` database readiness).
* Ship logs to the host platform (Render) in production.
* Record relevant application errors and operational events, plus persisted audit logs for mutating requests.

---

## 5. Business Rules

* A user may belong to multiple organizations.
* An organization may contain multiple teams.
* A team belongs to one organization.
* A project belongs to one organization.
* A project may have multiple members.
* A team may be assigned to multiple projects.
* An issue belongs to one project.
* An issue may have one assignee.
* An issue may belong to one sprint at a time.
* A sprint belongs to one project.
* Only authorized organization members may access organization resources.
* Only authorized project members may access project resources.
* Role and policy requirements must be enforced by the backend API.
* Important entity changes shall generate activity history records.

---

## 6. Constraints

* Backend development shall use ASP.NET Core.
* Frontend development shall use Angular.
* Entity Framework Core shall be used for ORM functionality.
* PostgreSQL (Neon) shall be used as the primary relational database.
* REST APIs shall be used for standard client-server communication.
* SignalR shall be used for real-time communication.
* Docker shall be used for containerization.
* GitHub Actions shall be used for CI (deployment is manual via Render/Vercel).
* Neon, Render, Vercel, Supabase Storage, and Upstash shall be used for production deployment.

---

## 7. Assumptions

* Users have valid email addresses.
* Users require authentication before accessing protected resources.
* Organization owners or administrators manage organization membership.
* Project permissions depend on organization membership and project membership.
* External integrations may occasionally become unavailable.
* The application must handle integration failures without crashing.

---

## 8. Out of Scope for Initial Development

The following features are excluded from the initial MVP:

* Mobile applications.
* Advanced billing systems.
* AI-based issue generation.
* Advanced analytics.
* Custom workflow builders.
* Marketplace integrations.
* Video conferencing.
* Multi-language support.
* Enterprise Single Sign-On.
