using StackExchange.Redis;

namespace DevFlow.Infrastructure.Caching;

/// <summary>
/// Normalizes Redis connection strings. Accepts both StackExchange.Redis format
/// (<c>host:port,password=...,ssl=True</c>) and URL format (<c>redis://</c> / <c>rediss://</c>,
/// as provisioned by Upstash), forcing TLS for <c>rediss://</c>.
/// </summary>
public static class RedisConnection
{
    public static ConfigurationOptions Parse(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        var trimmed = connectionString.Trim();

        // SE.Redis format ("host:port,password=...") also parses as a `redis:` URI, so the URL
        // branch must require an authority ("://").
        return trimmed.Contains("://", StringComparison.Ordinal)
               && Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
               && uri.Scheme is "redis" or "rediss"
            ? FromUrl(uri)
            : ConfigurationOptions.Parse(trimmed);
    }

    private static ConfigurationOptions FromUrl(Uri uri)
    {
        var options = new ConfigurationOptions
        {
            EndPoints = { $"{uri.Host}:{uri.Port}" },
            Ssl = uri.Scheme == "rediss",
            // A cache must never block startup or take requests down with it: connect in the
            // background and fail open (handled by DistributedCacheService) while Redis is cold.
            AbortOnConnectFail = false,
            ConnectRetry = 2,
            ConnectTimeout = 5000,
        };

        if (!string.IsNullOrEmpty(uri.UserInfo))
        {
            var parts = uri.UserInfo.Split(':', 2);
            if (parts.Length == 2)
            {
                options.User = Uri.UnescapeDataString(parts[0]);
                options.Password = Uri.UnescapeDataString(parts[1]);
            }
            else
            {
                options.Password = Uri.UnescapeDataString(parts[0]);
            }
        }

        return options;
    }
}
