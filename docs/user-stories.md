# DevFlow — User Stories

> **Status:** stories US-AUTH-001 … US-OPS-004 are implemented except automated
> deployment (US-OPS-003 — deployment is manual; see
> [`runbooks/free-deployment.md`](runbooks/free-deployment.md)) and production
> health monitoring is platform logs + `/health` endpoints (US-OPS-004).

## 1. Authentication

### US-AUTH-001

As a visitor, I want to register an account so that I can use DevFlow.

### US-AUTH-002

As a registered user, I want to log in securely so that I can access protected resources.

### US-AUTH-003

As a user, I want my access to be restricted based on my permissions so that organizational data remains secure.

---

## 2. Organization Management

### US-ORG-001

As a user, I want to create an organization so that I can manage teams and projects.

### US-ORG-002

As an Organization Owner or Admin, I want to update organization details so that organization information remains accurate.

### US-ORG-003

As a user, I want to create an organization and become its Owner so that I can manage its teams and projects.

### US-ORG-006

As an Organization Owner, I want to add users to the organization so that they can collaborate.

### US-ORG-004

As an Organization Owner, I want to remove organization members so that I can control organization access.

### US-ORG-005

As an organization member, I want to view the organizations I belong to so that I can access my workspaces.

---

## 3. Team Management

### US-TEAM-001

As an Organization Owner or Admin, I want to create teams so that users can be grouped effectively.

### US-TEAM-002

As an authorized organization member, I want to add users to teams so that they can collaborate.

### US-TEAM-003

As an authorized organization member, I want to remove users from teams so that team membership remains accurate.

### US-TEAM-004

As a team member, I want to view my teams so that I can access relevant projects.

---

## 4. Project Management

### US-PROJ-001

As an Organization Owner or Admin, I want to create projects so that work can be organized.

### US-PROJ-002

As a Project Manager, I want to update project information so that project details remain accurate.

### US-PROJ-003

As a Project Manager, I want to add members to projects so that users can collaborate.

### US-PROJ-004

As a Project Manager, I want to assign teams to projects so that teams can work on projects.

### US-PROJ-005

As a user, I want to search projects so that I can quickly find relevant projects.

### US-PROJ-006

As a user, I want to filter and sort projects so that I can organize project results.

### US-PROJ-007

As a user, I want paginated project results so that large collections can be retrieved efficiently.

---

## 5. Issue Management

### US-ISSUE-001

As a project member, I want to create issues so that work can be tracked.

### US-ISSUE-002

As an authorized project member, I want to assign issues so that responsibility is clear.

### US-ISSUE-003

As a developer, I want to update issue statuses so that project progress remains accurate.

### US-ISSUE-004

As a project member, I want to assign issue priorities so that important work can be identified.

### US-ISSUE-005

As a project member, I want to comment on issues so that I can collaborate with other members.

### US-ISSUE-006

As a project member, I want to view issue activity history so that I can understand previous changes.

### US-ISSUE-007

As a project member, I want to search issues so that I can quickly find relevant work.

### US-ISSUE-008

As a project member, I want to filter issues so that I can focus on relevant tasks.

### US-ISSUE-009

As a user, I want paginated issue results so that large datasets can be retrieved efficiently.

---

## 6. Kanban Board

### US-KANBAN-001

As a project member, I want to view issues on a Kanban board so that I can visualize project progress.

### US-KANBAN-002

As an authorized project member, I want to drag issues between columns so that I can update their statuses.

### US-KANBAN-003

As a project member, I want to filter Kanban issues so that I can focus on relevant work.

---

## 7. Sprint Management

### US-SPRINT-001

As a Project Manager, I want to create sprints so that work can be planned.

### US-SPRINT-002

As a Project Manager, I want to add issues to a sprint backlog so that upcoming work can be organized.

### US-SPRINT-003

As a Project Manager, I want to start a sprint so that planned work can begin.

### US-SPRINT-004

As a Project Manager, I want to complete a sprint so that completed work can be recorded.

### US-SPRINT-005

As a project member, I want to view sprint history so that I can review previous work.

---

## 8. Real-Time Collaboration

### US-REALTIME-001

As a project member, I want issue changes to appear in real time so that I can see current project information.

### US-REALTIME-002

As a project member, I want new comments to appear in real time so that collaboration is faster.

### US-REALTIME-003

As a user, I want to receive notifications about relevant activities so that I remain informed.

---

## 9. Integrations

### US-INT-001

As a project member, I want to upload issue attachments so that relevant files can be shared.

### US-INT-002

As a user, I want to receive email notifications so that I can remain informed outside the application.

### US-INT-003

As a project Manager, I want to link a GitHub repository to a project and see its summary (description, open issues, default branch) so that development activity can be integrated with DevFlow.

---

## 10. Administration

### US-ADMIN-001

As a user with the global Admin role, I want to view platform counts (organizations, active projects, open issues, audit events) so that I can administer the platform.

### US-ADMIN-002

As a System Administrator, I want to view organizations so that I can monitor platform usage.

### US-ADMIN-003

As a System Administrator, I want to view administrative reports so that I can understand platform activity.

---

## 11. DevOps and Operations

### US-OPS-001

As a developer, I want automated builds so that code changes are validated consistently.

### US-OPS-002

As a developer, I want automated tests so that regressions can be detected.

### US-OPS-003

As a development team, I want repeatable deployment so that releases are reliable. (Deployment is currently manual via the Render/Vercel dashboards and `render.yaml`/`vercel.json`; CI validates but does not deploy.)

### US-OPS-004

As an operator, I want health monitoring and application telemetry so that production issues can be detected. (Implemented as `/health` + `/health/ready` endpoints and structured platform logs; no external monitoring service.)
