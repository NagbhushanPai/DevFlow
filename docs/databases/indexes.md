# DevFlow — Database Indexes

> Source: `HasIndex` calls in
> `backend/src/DevFlow.Infrastructure/Persistence/Configurations`.
> PostgreSQL creates a B-tree per index. Add indexes only for measured query
> patterns; the search/filter/sort shapes below are proposals, not schema.

## Implemented indexes

| Table | Index | Unique | Purpose |
| --- | --- | --- | --- |
| AspNetUsers | `NormalizedEmail` (Identity default) | yes | login lookup |
| Organizations | `Name` | no | org listing/search |
| OrganizationMembers | (`OrganizationId`, `UserId`) | **yes** | membership + authz |
| Teams | (`OrganizationId`, `Name`) | no | org team lookup |
| TeamMembers | (`TeamId`, `UserId`) | **yes** | membership |
| Projects | `Key` | **yes (global)** | issue-number prefix `WEB-42` |
| Projects | (`OrganizationId`, `Name`) | no | org project listing |
| ProjectMembers | (`ProjectId`, `UserId`) | **yes** | membership + authz |
| ProjectTeams | (`ProjectId`, `TeamId`) | **yes** | assignment |
| Issues | (`ProjectId`, `IssueNumber`) | **yes** | identity + lookup |
| Comments | `IssueId` | no | chronological thread |
| IssueHistories | `IssueId` | no | history timeline |
| Attachments | `IssueId` | no | issue files |
| Labels | (`ProjectId`, `Name`) | **yes** | per-project labels |
| IssueLabels | (`IssueId`, `LabelId`) | **yes** | membership |
| IssueLinks | (`SourceIssueId`, `TargetIssueId`, `LinkType`) | **yes** | link identity |
| Notifications | (`UserId`, `IsRead`) | no | unread badge/list |
| RefreshTokens | `TokenHash` | **yes** | refresh lookup/rotation |
| RefreshTokens | `UserId` | no | revoke-all on replay |
| AuditLogs | (`CreatedAtUtc`, `UserId`) | no | admin activity queries |

## Query patterns (covered today)

- Paginated, sorted, searched project/issue lists (max page size 100) —
  served by the unique/composite indexes above plus DTO projections.
- Membership checks on every authorized request — composite unique indexes.
- Notification unread count — (`UserId`, `IsRead`).

## Candidate future indexes (validate before adding)

- Issues: (`ProjectId`, `Status`, `Priority`), (`ProjectId`, `AssigneeId`),
  (`ProjectId`, `CreatedAtUtc`) for board/list ordering at scale.
- Projects: (`OrganizationId`, `Status`) for filtered listings.
- Comments/History: (`IssueId`, `CreatedAtUtc`) if timelines grow large.

## Search & pagination strategy

Search is `ILIKE` substring matching (wildcards escaped) on project name/key
and issue title — correct and simple at current scale; no full-text search.
Pagination is offset-based (`page`/`pageSize`, clamped 1–100) with
deterministic ordering (sort field + `Id` tie-break where needed).