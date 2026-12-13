using DevFlow.Infrastructure.Persistence;
using Npgsql;

namespace DevFlow.UnitTests.Infrastructure;

public sealed class PostgresConnectionStringTests
{
    [Fact]
    public void Normalize_NeonUri_ConvertsToKeyValueWithSsl()
    {
        var normalized = PostgresConnectionString.Normalize(
            "postgresql://neondb_owner:secret@ep-example.ap-southeast-1.aws.neon.tech/neondb?sslmode=require&channel_binding=require");

        var parsed = new NpgsqlConnectionStringBuilder(normalized);
        Assert.Equal("ep-example.ap-southeast-1.aws.neon.tech", parsed.Host);
        Assert.Equal("neondb", parsed.Database);
        Assert.Equal("neondb_owner", parsed.Username);
        Assert.Equal("secret", parsed.Password);
        Assert.Equal(SslMode.Require, parsed.SslMode);
        Assert.DoesNotContain("channel_binding", normalized);
    }

    [Fact]
    public void Normalize_QuotedUri_TrimsQuotes()
    {
        var normalized = PostgresConnectionString.Normalize("\"postgresql://user:pass@host/db?sslmode=require\"");
        Assert.DoesNotContain("\"", normalized);
        Assert.Equal(SslMode.Require, new NpgsqlConnectionStringBuilder(normalized).SslMode);
    }

    [Fact]
    public void Normalize_KeyValue_PassesThrough()
    {
        const string connectionString = "Host=localhost;Port=5432;Database=DevFlowDb;Username=postgres;Password=pw;SSL Mode=Require";
        Assert.Equal(connectionString, PostgresConnectionString.Normalize(connectionString));
    }

    [Fact]
    public void Normalize_Blank_Throws()
        => Assert.Throws<ArgumentException>(() => PostgresConnectionString.Normalize(" "));
}
