using System.Text.Json;
using DevFlow.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace DevFlow.Infrastructure.Caching;

/// <summary>
/// Fail-open cache: a Redis outage (cold start, eviction, network) logs and degrades to
/// "no cache" instead of failing the request. The database remains the source of truth.
/// </summary>
public sealed partial class DistributedCacheService(
    IDistributedCache cache,
    ILogger<DistributedCacheService> logger) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
    {
        try
        {
            var payload = await cache.GetStringAsync(key, cancellationToken);
            return payload is null ? default : JsonSerializer.Deserialize<T>(payload, JsonOptions);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogCacheUnavailable(logger, ex, key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        try
        {
            await cache.SetStringAsync(
                key,
                JsonSerializer.Serialize(value, JsonOptions),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = lifetime },
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogCacheUnavailable(logger, ex, key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            await cache.RemoveAsync(key, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogCacheUnavailable(logger, ex, key);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, EventId = 1, Message = "Cache operation failed for key {Key}; continuing without cache")]
    private static partial void LogCacheUnavailable(ILogger logger, Exception exception, string key);
}

