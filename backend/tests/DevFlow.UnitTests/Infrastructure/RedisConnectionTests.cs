using System.Net;
using DevFlow.Infrastructure.Caching;

namespace DevFlow.UnitTests.Infrastructure;

public sealed class RedisConnectionTests
{
    private static bool HasEndpoint(StackExchange.Redis.ConfigurationOptions options, string host, int port) =>
        options.EndPoints.OfType<DnsEndPoint>().Any(ep => ep.Host == host && ep.Port == port);

    [Fact]
    public void Parse_RedissUrl_ForcesTls_AndFailOpen()
    {
        var options = RedisConnection.Parse("rediss://default:s3cret@eu1.upstash.io:6379");

        Assert.True(options.Ssl);
        Assert.False(options.AbortOnConnectFail);
        Assert.Equal("default", options.User);
        Assert.Equal("s3cret", options.Password);
        Assert.True(HasEndpoint(options, "eu1.upstash.io", 6379));
    }

    [Fact]
    public void Parse_RedisUrl_NoTls()
    {
        var options = RedisConnection.Parse("redis://localhost:6379");
        Assert.False(options.Ssl);
        Assert.True(HasEndpoint(options, "localhost", 6379));
    }

    [Fact]
    public void Parse_StackExchangeFormat_PassesThrough()
    {
        var options = RedisConnection.Parse("redis:6379,password=pw,ssl=True");
        Assert.True(options.Ssl);
        Assert.Equal("pw", options.Password);
    }

    [Fact]
    public void Parse_Blank_Throws()
        => Assert.Throws<ArgumentException>(() => RedisConnection.Parse("  "));
}
