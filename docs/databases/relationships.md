# DevFlow — Database Relationships

> Source: Fluent configurations in
> `backend/src/DevFlow.Infrastructure/Persistence/Configurations`.
> `NoAction` is used where a second FK to the same table would otherwise
> create multiple cascade paths (PostgreSQL/SQL Server restriction).

## 1. Relationship map

```text
ApplicationUser (AspNetUsers)
  ├── OrganizationMember ── Organization ──┬── Team ──── TeamMember ── User
  │                                        ├── Project ─┬─ ProjectMember ─ User
  │                                        │            ├─ ProjectTeam ── Team
  │                                        │            ├─ Sprint
  │                                        │            ├─ Label ── IssueLabel ── Issue
  │                                        │            └─ Issue ─┬─ Comment
  │                                        │                      ├─ Attachment
  │                                        │                      ├─ IssueHistory
  │                                        │                      ├─ IssueLabel
  │                                        │                      └─ IssueLink (source/target)
  ├── Project.OwnerId / Issue.ReporterId / Issue.AssigneeId /
  │   Comment.AuthorId / Attachment.UploadedById / IssueHistory.ChangedById (NoAction)
  ├── Notification (Cascade), RefreshToken (Cascade)
```

Many-to-many (explicit join entities): User↔Organization, User↔Team,
User↔Project, Team↔Project, Issue↔Label, Issue↔Issue (links).

## 2. Delete behavior (implemented)

| Parent → Child | Behavior |
| --- | --- |
| Organization → OrganizationMember, Team | Cascade |
| Organization → Project | **Restrict** |
| Team → TeamMember, ProjectTeam | Cascade |
| Project → ProjectMember, ProjectTeam, Sprint, Label, Issue | Cascade |
| Sprint → Issue | **NoAction** (issues keep `SprintId`; sprint service nulls it in-app) |
| Issue → Comment, Attachment, IssueHistory, IssueLabel | Cascade |
| Issue → IssueLink (source) | Cascade; (target) **NoAction** |
| Label → IssueLabel | **NoAction** |
| User → Notification, RefreshToken | Cascade |
| User → Project(owner), ProjectMember, Issue(reporter/assignee), Comment, Attachment, IssueHistory | **NoAction** |

Notes:

- Issue and Comment deletion is an application-level soft delete
  (`IsDeleted`/`DeletedAtUtc`); hard deletes above are schema fallbacks.
- Project deletion is a hard delete (Manager only) and cascades per above.
- Organization deletion cascades members/teams but is blocked while projects
  exist (Restrict).

## 3. Application-enforced rules (not FKs)

- Team/project members must belong to the organization.
- Assigned team and project must share an organization.
- Sprint and its issues must share a project (assign checks both).
- Issue assignee must be able to access the project (Developer+ required to create/update).
- The organization owner and project owner cannot be removed/demoted.
- At most one `Active` sprint per project.
- Assigning a team does not create project memberships.