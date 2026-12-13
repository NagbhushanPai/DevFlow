# DevFlow API reference

Base path `/api` (same-origin locally via the dev proxy/nginx; absolute
`API_BASE_URL` origin in production). Swagger/OpenAPI UI is available at
`/swagger` only when `ASPNETCORE_ENVIRONMENT=Development`.

## Conventions

| Topic | Behavior |
| --- | --- |
| Errors | RFC 9457 Problem Details (`application/problem+json`) with `status`, `title`, `detail`, `traceId`; validation errors add `errors`. Rate limits: `429` + Problem Details. |
| Pagination | `page` (default 1), `pageSize` (default 20, max 100) → `{ items, page, pageSize, totalCount }` |
| Auth header | `Authorization: Bearer <access token>` (JWT, 15 min default) |
| Timestamps | UTC ISO 8601 with `Z` suffix (`CreatedAtUtc`, …) |
| Enums | Numeric in JSON (`type`, `status`, `priority`, project/sprint status, project role) — see [entities](databases/entities.md) |

## Authentication (`/api/auth`)

| Method | Path | Notes |
| --- | --- | --- |
| POST | `/register` | Strict auth rate limit (10/min/IP). Returns tokens + sets refresh cookie. |
| POST | `/login` | Lockout: 15 min after 5 failures. Returns tokens + sets refresh cookie. |
| POST | `/refresh` | Exchanges the `devflow_refresh` cookie; rotates it. `401` without cookie, `403` without the cross-site header. |
| POST | `/logout` | Revokes the refresh token, clears cookie → `204`. |

Access tokens are returned in the body and kept in memory by the SPA. Refresh
tokens are opaque, stored hashed, rotated on every use; replaying a rotated
token revokes all of the user's sessions. Cookie: `HttpOnly`, `Path=/api/auth`,
`SameSite=Strict` by default; with `Cookies:CrossSite=true` it becomes
`SameSite=None; Secure` and cookie-authenticated calls require
`X-DevFlow-Client: devflow-web` (CSRF defence).

## Organizations & teams

| Method | Path |
| --- | --- |
| POST / GET | `/api/organizations` — create (creator becomes `Owner`) / list mine |
| GET / PUT / DELETE | `/api/organizations/{organizationId}` — delete is Owner-only |
| GET | `/api/organizations/{organizationId}/members` |
| PUT / DELETE | `/api/organizations/{organizationId}/members/{userId}` — Owner-only; role `Admin`/`Member` only, owner immutable |
| GET / POST | `/api/organizations/{organizationId}/teams` — Owner/Admin create |
| GET / PUT / DELETE | `/api/teams/{teamId}` |
| GET | `/api/teams/{teamId}/members` |
| PUT / DELETE | `/api/teams/{teamId}/members/{userId}` — Owner/Admin; user must be org member |

## Projects

| Method | Path |
| --- | --- |
| POST / GET | `/api/projects` — create requires org Owner/Admin; list supports `search`, `status`, `sortBy` (`name`/`key`/`createdAt`), `descending`, pagination |
| GET / PUT / DELETE | `/api/projects/{id}` — PUT/DELETE Manager-only; delete hard-deletes (cascades) |
| GET / PUT / DELETE | `/api/projects/{id}/members[/{userId}]` — Manager-only writes; member must belong to the org; owner stays Manager |
| GET / PUT / DELETE | `/api/projects/{id}/teams[/{teamId}]` — Manager-only writes; same-organization team only |
| PUT | `/api/projects/{id}/github` — link `{ owner, name }` (both or neither) |
| GET | `/api/projects/{id}/github/summary` — live GitHub summary or `null` when unlinked |

## Issues, comments, history

| Method | Path |
| --- | --- |
| GET / POST | `/api/projects/{projectId}/issues` — POST requires Developer+ |
| GET / PUT / DELETE | `/api/issues/{id}` — DELETE requires Developer+ (own or Manager); soft delete |
| GET / POST | `/api/issues/{issueId}/comments` — POST requires Developer+ |
| DELETE | `/api/comments/{id}` — author-only; soft delete |
| GET | `/api/issues/{issueId}/history` — per-field change history, newest first |
| GET | `/api/users/me`, `/api/users/lookup?query=…` — profile, member-picker search |

Issue list filters: `search`, `status`, `priority`, `assigneeId`, `type`,
`sortBy`, `descending`, pagination. Updates that change tracked fields write
`IssueHistory` rows and broadcast `issueUpdated`.

## Sprints

| Method | Path |
| --- | --- |
| GET / POST | `/api/projects/{projectId}/sprints` |
| PUT / DELETE | `/api/sprints/{id}` — DELETE blocked for active sprints |
| POST | `/api/sprints/{id}/start` / `/complete` — Manager; one active sprint per project |
| GET | `/api/projects/{projectId}/backlog` |
| GET / PUT / DELETE | `/api/sprints/{id}/issues[/{issueId}]` — backlog assignment |

## Attachments

| Method | Path |
| --- | --- |
| GET / POST | `/api/issues/{issueId}/attachments` — multipart upload, Developer+ |
| GET | `/api/attachments/{id}/download` — streamed to project members |
| DELETE | `/api/attachments/{id}` — uploader or Manager |

Allow-listed types only (png/jpeg/gif/webp, pdf, txt/log/md/csv/json, zip,
docx/xlsx/pptx), max 25 MB, content type derived server-side from the
extension. Files are stored privately (Supabase S3 or local disk) under an
opaque key and served only through this API.

## Notifications

| Method | Path |
| --- | --- |
| GET | `/api/notifications` — mine, newest first |
| GET | `/api/notifications/unread-count` |
| POST | `/api/notifications/{id}/read`, `/api/notifications/read-all` |

## Health

| Path | Meaning |
| --- | --- |
| `GET /health` | Liveness — no DB check (cheap during platform wake-ups) |
| `GET /health/ready` | Readiness — checks the database |

## Realtime (SignalR)

Hub: `/hubs/issues` (connect with `?access_token=…`; browsers cannot set
WebSocket headers). Client calls: `JoinProject(projectId)` (membership
required), `LeaveProject(projectId)`. Server events:

- `issueCreated`, `issueUpdated` (issue payload), `issueDeleted` (issue id)
- `commentAdded` (comment), `commentDeleted` (`{ issueId, commentId }`)
- `notificationCreated` (notification payload, per-user message)
