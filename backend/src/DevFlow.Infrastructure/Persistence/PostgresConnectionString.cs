using Npgsql;

namespace DevFlow.Infrastructure.Persistence;

/// <summary>
/// Normalizes PostgreSQL connection strings. Neon (and most PaaS providers) display URIs
/// (<c>postgresql://user:pass@host/db?sslmode=require</c>), which Npgsql does not accept
/// directly, so URIs are converted to key-value form. Key-value strings pass through unchanged
/// (surrounding quotes trimmed). Unknown query parameters (e.g. <c>channel_binding</c>) are dropped.
/// </summary>
public static class PostgresConnectionString
{
    public static string Normalize(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        var trimmed = connectionString.Trim().Trim('"').Trim('\'');

        if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        var uri = new Uri(trimmed);
        var userInfo = Uri.UnescapeDataString(uri.UserInfo);
        var separatorIndex = userInfo.IndexOf(':');
        var username = separatorIndex >= 0 ? userInfo[..separatorIndex] : userInfo;
        var password = separatorIndex >= 0 ? userInfo[(separatorIndex + 1)..] : string.Empty;

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.Trim('/')),
            Username = username,
            Password = password,
            SslMode = SslMode.Require,
        };

        return builder.ToString();
    }
}
