using DevFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DevFlow.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Organization> Organizations { get; }

    DbSet<OrganizationMember> OrganizationMembers { get; }

    DbSet<Team> Teams { get; }

    DbSet<TeamMember> TeamMembers { get; }

    DbSet<Project> Projects { get; }

    DbSet<ProjectMember> ProjectMembers { get; }

    DbSet<ProjectTeam> ProjectTeams { get; }

    DbSet<Sprint> Sprints { get; }

    DbSet<Issue> Issues { get; }

    DbSet<Comment> Comments { get; }

    DbSet<Attachment> Attachments { get; }

    DbSet<IssueHistory> IssueHistories { get; }

    DbSet<Label> Labels { get; }

    DbSet<IssueLabel> IssueLabels { get; }

    DbSet<IssueLink> IssueLinks { get; }

    DbSet<Notification> Notifications { get; }

    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<AuditLog> AuditLogs { get; }

    /// <summary>
    /// Change tracker of the underlying <see cref="DbContext"/>. Lets read-only services detach
    /// tracked entities loaded by authorization helpers (e.g. <c>SingleOrDefaultAsync</c> lookups)
    /// instead of keeping them tracked in the shared scoped context.
    /// </summary>
    ChangeTracker ChangeTracker { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
