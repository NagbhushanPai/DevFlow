# DevFlow — User Roles and Permissions

Authorization is enforced by the backend (`OrganizationAuthorizationService`,
`ProjectAuthorizationService`); the Angular UI only mirrors it for display.
Authentication alone grants nothing — organization/project membership does.

## 1. Role sets (as implemented)

| Level | Roles (source) | Stored as |
| --- | --- | --- |
| Global Identity roles (`Roles`, seeded on startup) | `Admin`, `Manager`, `Developer` | Identity roles; issued as JWT role claims |
| Organization membership (`OrganizationRoles`) | `Owner`, `Admin`, `Member` | `OrganizationMember.Role` (string, max 100) |
| Team membership (`TeamRoles`) | `Lead`, `Developer`, `Viewer` | `TeamMember.Role` (string, max 100) |
| Project membership (`ProjectMemberRole` enum) | `Manager` (1), `Developer` (2), `Viewer` (3) — lower = stronger | `ProjectMember.Role` (string conversion) |

## 2. Global roles

- **`Admin`** — the only role that can sign in to the legacy Admin portal
  (`/Account/Login`, fallback policy in `DevFlow.Admin/Program.cs`). The demo
  admin also holds `Manager`.
- **`Manager` / `Developer`** — Identity roles carried in the JWT; no endpoint
  currently gates on them directly (project/organization roles govern access).

## 3. Organization roles

| Capability | Owner | Admin | Member |
| --- | --- | --- | --- |
| View organization, teams, members | ✓ | ✓ | ✓ |
| Update organization settings | ✓ | ✓ | — |
| Create/update/delete teams; manage team members | ✓ | ✓ | — |
| Manage organization members (add/remove/change role) | ✓ | — | — |
| Delete the organization | ✓ | — | — |
| Create projects | ✓ | ✓ | — |

Guardrails (`OrganizationManagementService`):

- Creating an organization makes the creator its `Owner`.
- Only `Admin`/`Member` may be assigned through the API — `Owner` cannot be
  granted or changed that way.
- The owner's role cannot be changed and the owner cannot be removed, so an
  organization always retains an owner.
- Member/team membership changes are idempotent upserts.
- Team/project members must already belong to the organization.

## 4. Project roles and effective role

Effective role = explicit `ProjectMember` role, raised to `Manager` when the
user is an organization `Owner`/`Admin` of the project's organization (even
without a project membership row). This also applies to SignalR group joins.

| Capability | Manager | Developer | Viewer |
| --- | --- | --- | --- |
| Read project, issues, comments, history, sprints, board, attachments | ✓ | ✓ | ✓ |
| Create/update issues, move cards on the board, comment, upload attachments | ✓ | ✓ | — |
| Delete own issues/comments/attachments | ✓ | ✓ (own only) | — |
| Update project, manage members/teams, link GitHub repo | ✓ | — | — |
| Sprint create/edit/delete/start/complete; backlog assignment | ✓ | — | — |
| Delete the project | ✓ | — | — |

Additional rules:

- Project lists include projects where the user is a member, plus every project
  in organizations they own/administer.
- The project owner must remain a `Manager` and cannot be removed.
- Assigning a team to a project does **not** grant its members project access.
- Deleting an attachment requires `Developer`+; only the uploader or a
  `Manager` may delete it. Comment deletion is author-only (soft delete).
- Issue creation requires `Developer`+ and assigns the next per-project number
  via the concurrency-token `NextIssueNumber`.

## 5. Principles

- Backend authorization is authoritative; frontend guards are UX only.
- Team assignment and project membership are separate concepts.
- Organization membership is the tenancy boundary for teams and projects.
