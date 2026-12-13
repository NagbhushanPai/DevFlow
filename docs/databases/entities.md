# DevFlow — Database Entities

> Source of truth: domain entities in `backend/src/DevFlow.Domain/Entities`,
> enums in `DevFlow.Domain/Enums`, users in
> `DevFlow.Infrastructure/Identity/ApplicationUser.cs`, mappings in
> `DevFlow.Infrastructure/Persistence/Configurations`. All keys are `Guid`;
> `BaseEntity` adds `CreatedAtUtc` / `UpdatedAtUtc` (UTC `DateTime`). Enums are
> persisted as strings (max 50) except where noted.

## 1. Identity — `ApplicationUser : IdentityUser<Guid>`

AspNetUsers table (IdentityCore): `Id`, `UserName`, `NormalizedUserName`,
`Email`, `NormalizedEmail` (unique via Identity), `EmailConfirmed`,
`PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, lead/lockout fields
(`LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`), `PhoneNumber`, plus:

| Field | Type | Notes |
| --- | --- | --- |
| `FirstName` | string(100), required | |
| `LastName` | string(100), required | |

Global Identity roles (seeded): `Admin`, `Manager`, `Developer`.
Password policy: 8+ chars, digit + lower + upper + non-alphanumeric; unique
email; lockout after 5 failures for 15 minutes.

## 2. Organization aggregate

| Entity | Fields (beyond `Id`, `CreatedAtUtc`, `UpdatedAtUtc?`) |
| --- | --- |
| `Organization` | `Name`, `Description?`, `OwnerId` (creator). *(No `Slug`/`IsActive`.)* |
| `OrganizationMember` | `OrganizationId`, `UserId`, `Role` string(100): `Owner`\|`Admin`\|`Member` |
| `Team` | `OrganizationId`, `Name`, `Description?` |
| `TeamMember` | `TeamId`, `UserId`, `Role` string(100): `Lead`\|`Developer`\|`Viewer` |

## 3. Project aggregate

| Entity | Fields |
| --- | --- |
| `Project` | `OrganizationId`, `Name`(200), `Key`(20, globally unique, normalized uppercase 2–10 alnum), `Description?`(2000), `Status` (string enum, below), `OwnerId`, `NextIssueNumber` int = 1 (concurrency token), `GitHubRepositoryOwner?`(100), `GitHubRepositoryName?`(100). *(No dates/`IsArchived`; archiving is `Status=Archived`.)* |
| `ProjectMember` | `ProjectId`, `UserId`, `Role` enum string(50), `JoinedAtUtc` |
| `ProjectTeam` | `ProjectId`, `TeamId`, `AssignedAtUtc` |
| `Sprint` | `ProjectId`, `Name`(200), `Goal?`(1000), `Status` enum string(50), `StartDateUtc?`/`EndDateUtc?` (`DateTime`) |
| `Label` | `ProjectId`, `Name`(100), `Color?`(20) — persisted, no API yet |

## 4. Issue aggregate

| Entity | Fields |
| --- | --- |
| `Issue` | `ProjectId`, `SprintId?`, `ReporterId`, `AssigneeId?`, `IssueNumber` int, `Title`(300), `Description?`(5000), `Type`/`Status`/`Priority` enum strings(50), `IsDeleted`, `DeletedAtUtc?` (soft delete). *(No due date on the entity — see `docs/api.md` note.)* |
| `Comment` | `IssueId`, `AuthorId`, `Content`(5000), `IsDeleted`, `DeletedAtUtc?` (soft delete) |
| `IssueHistory` | `IssueId`, `ChangedById` (required), `FieldName`(100), `OldValue?`(2000), `NewValue?`(2000) — replaces the old `ActivityHistory`/`ActorId`/`ActionType` design; one row per tracked field change |
| `Attachment` | `IssueId`, `UploadedById`, `FileName`(255), `StorageKey`(500, opaque private key), `ContentType`(255), `FileSize` long |
| `IssueLabel` | `IssueId`, `LabelId` — persisted, no API yet |
| `IssueLink` | `SourceIssueId`, `TargetIssueId`, `LinkType`(50) — persisted, no API yet |

## 5. Notifications, sessions, audit

| Entity | Fields |
| --- | --- |
| `Notification` | `UserId`, `Title`(200), `Message`(2000), `IsRead`, `ReadAtUtc?` |
| `RefreshToken` | `UserId`, `TokenHash`(500, unique), `ExpiresAtUtc`, `RevokedAtUtc?` |
| `AuditLog` | `UserId?`, `Action`(100), `HttpMethod`(10), `Path`(500), `StatusCode`, `IpAddress?`(100), `UserAgent?`(1000), `TraceId?`(100) |

## 6. Enums (numeric values as in code; stored as strings)

| Enum | Values |
| --- | --- |
| `IssueType` | Task=1, Bug=2, Story=3 *(no Improvement)* |
| `IssueStatus` | Backlog=1, Todo=2, InProgress=3, InReview=4, Done=5, Cancelled=6 |
| `IssuePriority` | Low=1, Medium=2, High=3, Critical=4 |
| `ProjectStatus` | Planning=1, Active=2, OnHold=3, Completed=4, Archived=5 |
| `SprintStatus` | Planned=1, Active=2, Completed=3, Cancelled=4 |
| `ProjectMemberRole` | Manager=1, Developer=2, Viewer=3 (lower = stronger) |

Organization/team roles are validated string constants, not enums.

## 7. Design decisions

- Explicit join entities (`OrganizationMember`, `TeamMember`, `ProjectMember`,
  `ProjectTeam`, `IssueLabel`) instead of implicit many-to-many tables.
- UTC `DateTime` everywhere (`CreatedAtUtc` …); EF value converters normalize
  to UTC on write. Sprint dates are timestamps, not `DateOnly`.
- Issue numbers: `Project.NextIssueNumber` is a concurrency token, so
  concurrent creation retries instead of colliding; `(ProjectId, IssueNumber)`
  is unique and displayed as `{Key}-{IssueNumber}` (e.g. `WEB-42`).
- Attachments store an opaque `StorageKey`, never a public URL; bytes live in
  Supabase S3 or local disk and are served only through the authorized API.
- Labels/links are persisted but have no endpoints/UI yet — do not document
  them as features.