# DevFlow — Entity Relationship Diagram

> Source: `backend/src/DevFlow.Domain/Entities` +
> `DevFlow.Infrastructure/Persistence/Configurations`. `<missing>` marks
> fields that do not exist yet (e.g. labels/links are persisted but have no
> API). Timestamps are `CreatedAtUtc`/`UpdatedAtUtc` (`DateTime`, UTC).

```mermaid
erDiagram
    APPLICATION_USER ||--o{ ORGANIZATION_MEMBER : belongs_to
    ORGANIZATION ||--o{ ORGANIZATION_MEMBER : contains
    ORGANIZATION ||--o{ TEAM : contains
    APPLICATION_USER ||--o{ TEAM_MEMBER : joins
    TEAM ||--o{ TEAM_MEMBER : contains
    ORGANIZATION ||--o{ PROJECT : owns
    APPLICATION_USER ||--o{ PROJECT_MEMBER : participates
    PROJECT ||--o{ PROJECT_MEMBER : contains
    TEAM ||--o{ PROJECT_TEAM : assigned_to
    PROJECT ||--o{ PROJECT_TEAM : contains
    PROJECT ||--o{ ISSUE : contains
    PROJECT ||--o{ SPRINT : contains
    SPRINT ||--o{ ISSUE : contains
    APPLICATION_USER ||--o{ ISSUE : reports
    APPLICATION_USER ||--o{ ISSUE : assigned_to
    ISSUE ||--o{ COMMENT : contains
    APPLICATION_USER ||--o{ COMMENT : writes
    ISSUE ||--o{ ATTACHMENT : contains
    APPLICATION_USER ||--o{ ATTACHMENT : uploads
    ISSUE ||--o{ ISSUE_HISTORY : records
    APPLICATION_USER ||--o{ ISSUE_HISTORY : changes
    PROJECT ||--o{ LABEL : contains
    LABEL ||--o{ ISSUE_LABEL : tagged_with
    ISSUE ||--o{ ISSUE_LABEL : tagged_with
    ISSUE ||--o{ ISSUE_LINK : links_from
    ISSUE ||--o{ ISSUE_LINK : links_to
    APPLICATION_USER ||--o{ NOTIFICATION : receives
    APPLICATION_USER ||--o{ REFRESH_TOKEN : owns
    APPLICATION_USER ||--o{ AUDIT_LOG : performs

    APPLICATION_USER {
        Guid Id PK
        string Email
        string NormalizedEmail
        string PasswordHash
        string FirstName
        string LastName
        DateTimeOffset LockoutEnd
    }
    ORGANIZATION {
        Guid Id PK
        string Name
        string Description
        Guid OwnerId FK
    }
    ORGANIZATION_MEMBER {
        Guid Id PK
        Guid OrganizationId FK "unique with UserId"
        Guid UserId FK
        string Role "Owner/Admin/Member"
    }
    TEAM {
        Guid Id PK
        Guid OrganizationId FK
        string Name
        string Description
    }
    TEAM_MEMBER {
        Guid Id PK
        Guid TeamId FK "unique with UserId"
        Guid UserId FK
        string Role "Lead/Developer/Viewer"
    }
    PROJECT {
        Guid Id PK
        Guid OrganizationId FK
        string Name
        string Key "unique, global"
        string Description
        string Status "string enum"
        Guid OwnerId FK
        int NextIssueNumber "concurrency token"
        string GitHubRepositoryOwner
        string GitHubRepositoryName
    }
    PROJECT_MEMBER {
        Guid Id PK
        Guid ProjectId FK "unique with UserId"
        Guid UserId FK
        int Role "Manager/Developer/Viewer"
        DateTime JoinedAtUtc
    }
    PROJECT_TEAM {
        Guid Id PK
        Guid ProjectId FK "unique with TeamId"
        Guid TeamId FK
        DateTime AssignedAtUtc
    }
    SPRINT {
        Guid Id PK
        Guid ProjectId FK
        string Name
        string Goal
        string Status
        DateTime StartDateUtc
        DateTime EndDateUtc
    }
    ISSUE {
        Guid Id PK
        Guid ProjectId FK "unique with IssueNumber"
        Guid SprintId FK
        Guid ReporterId FK
        Guid AssigneeId FK
        int IssueNumber
        string Title
        string Description
        string Type
        string Status
        string Priority
        bool IsDeleted
    }
    COMMENT {
        Guid Id PK
        Guid IssueId FK
        Guid AuthorId FK
        string Content
        bool IsDeleted
    }
    ISSUE_HISTORY {
        Guid Id PK
        Guid IssueId FK
        Guid ChangedById FK
        string FieldName
        string OldValue
        string NewValue
    }
    ATTACHMENT {
        Guid Id PK
        Guid IssueId FK
        Guid UploadedById FK
        string FileName
        string StorageKey
        string ContentType
        long FileSize
    }
    LABEL {
        Guid Id PK
        Guid ProjectId FK "unique with Name"
        string Name
        string Color
    }
    ISSUE_LABEL {
        Guid Id PK
        Guid IssueId FK "unique with LabelId"
        Guid LabelId FK
    }
    ISSUE_LINK {
        Guid Id PK
        Guid SourceIssueId FK
        Guid TargetIssueId FK
        string LinkType
    }
    NOTIFICATION {
        Guid Id PK
        Guid UserId FK
        string Title
        string Message
        bool IsRead
        DateTime ReadAtUtc
    }
    REFRESH_TOKEN {
        Guid Id PK
        Guid UserId FK
        string TokenHash "unique"
        DateTime ExpiresAtUtc
        DateTime RevokedAtUtc
    }
    AUDIT_LOG {
        Guid Id PK
        Guid UserId FK
        string Action
        string HttpMethod
        string Path
        int StatusCode
        string IpAddress
        string TraceId
    }
```

Ownership hierarchy: Organization → Teams/Projects → (Members, ProjectTeams,
Sprints, Issues → Comments, Attachments, IssueHistory, IssueLabels, IssueLinks).
See [`relationships.md`](relationships.md) for delete behavior.