# DevFlow — Database Constraints

> Source: Fluent configurations in
> `backend/src/DevFlow.Infrastructure/Persistence/Configurations` plus the
> guard constants in the Application services. PostgreSQL is the provider
> (no custom schema/`dbo`). Enums are stored as strings (max 50).

## 1. Tables, lengths and required fields

| Table | Required / max length |
| --- | --- |
| AspNetUsers (`ApplicationUser`) | `FirstName`(100), `LastName`(100) required; Identity constrains email/name |
| Organizations | `Name`(200) required; `Description` app-limited to 1000 |
| OrganizationMembers | `Role`(100) required: Owner/Admin/Member |
| Teams | `Name`(200) required; `Description` app-limited to 1000 |
| TeamMembers | `Role`(100) required: Lead/Developer/Viewer |
| Projects | `Name`(200), `Key`(20), `Status` required; `Description`(2000); `NextIssueNumber` required + concurrency token |
| ProjectMembers | `Role` required; `JoinedAtUtc` required |
| ProjectTeams | `ProjectId`, `TeamId` required |
| Sprints | `Name`(200) required; `Goal`(1000); `Status` required |
| Issues | `Title`(300) required; `Description`(5000); `Type`/`Status`/`Priority` required |
| Comments | `Content`(5000) required |
| IssueHistories | `FieldName`(100) required; `OldValue`/`NewValue`(2000) |
| Attachments | `FileName`(255), `StorageKey`(500), `ContentType`(255), `FileSize` required |
| Labels | `Name`(100) required; `Color`(20) |
| IssueLinks | `LinkType`(50) required |
| Notifications | `Title`(200), `Message`(2000), `IsRead` required |
| RefreshTokens | `TokenHash`(500), `ExpiresAtUtc` required |
| AuditLogs | `Action`(100), `HttpMethod`(10), `Path`(500) required; `IpAddress`(100), `UserAgent`(1000), `TraceId`(100) optional |

## 2. Uniqueness

| Constraint | Columns |
| --- | --- |
| ApplicationUser | `NormalizedEmail` unique (Identity) |
| OrganizationMember | (`OrganizationId`, `UserId`) unique |
| TeamMember | (`TeamId`, `UserId`) unique |
| Project | `Key` **globally unique** (not per organization); (`OrganizationId`, `Name`) indexed, not unique |
| ProjectMember | (`ProjectId`, `UserId`) unique |
| ProjectTeam | (`ProjectId`, `TeamId`) unique |
| Issue | (`ProjectId`, `IssueNumber`) unique |
| Label | (`ProjectId`, `Name`) unique |
| IssueLabel | (`IssueId`, `LabelId`) unique |
| IssueLink | (`SourceIssueId`, `TargetIssueId`, `LinkType`) unique |
| RefreshToken | `TokenHash` unique |

## 3. Value rules (application layer)

- Project `Key`: normalized to uppercase, 2–10 alphanumeric characters.
- GitHub owner/repo: `^[A-Za-z0-9_.-]+$`, max 100; both or neither.
- Passwords: 8+ chars incl. digit, lower, upper, symbol; lockout 5× → 15 min.
- Attachments: extension allow-list, content type derived server-side,
  max 25 MB, non-empty; file name sanitized (max 200 chars).
- JWT secret: at least 32 UTF-8 bytes or the API refuses to start.
- Issue numbers: allocated from `Project.NextIssueNumber` (concurrency token);
  history rows are append-only in practice.
- No DB check constraints for dates: sprint/project dates are `DateTimeUtc`
  or status values, validated (if at all) in services.

## 4. Concurrency

`Project.NextIssueNumber` is an optimistic-concurrency token: concurrent
issue creation gets a `DbUpdateConcurrencyException` and retries instead of
reusing a number. EF is configured with retry-on-failure (3×, ≤10 s) for
transient Neon disconnects.