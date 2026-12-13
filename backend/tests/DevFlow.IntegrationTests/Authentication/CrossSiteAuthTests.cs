using System.Net;
using System.Net.Http.Json;

namespace DevFlow.IntegrationTests.Authentication;

/// <summary>
/// Cross-site cookie mode (Vercel → Render): <c>Cookies:CrossSite=true</c> makes the refresh cookie
/// SameSite=None+Secure and requires the <c>X-DevFlow-Client</c> header (CSRF defense) on
/// cookie-authenticated endpoints. Also covers <c>CORS_ALLOWED_ORIGINS</c> parsing.
/// </summary>
public sealed class CrossSiteAuthTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private HttpClient CreateCrossSiteClient() =>
        factory.WithWebHostBuilder(builder => builder.UseSetting("Cookies:CrossSite", "true"))
            .CreateClient(new() { HandleCookies = false });

    [Fact]
    public async Task Register_InCrossSiteMode_SetsNoneSecureCookie()
    {
        var client = CreateCrossSiteClient();
        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { FirstName = "X", LastName = "S", Email = $"xs-{Guid.NewGuid():N}@devflow.test", Password = "Test@123" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("devflow_refresh="));
        Assert.Contains("samesite=none", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Refresh_WithoutCsrfHeader_ReturnsForbidden_AndWithHeader_ReturnsOk()
    {
        var client = CreateCrossSiteClient();
        var register = await client.PostAsJsonAsync("/api/auth/register",
            new { FirstName = "X", LastName = "S", Email = $"xs-{Guid.NewGuid():N}@devflow.test", Password = "Test@123" });
        var cookie = RefreshCookie(register);

        Assert.Equal(HttpStatusCode.Forbidden, (await PostRefreshAsync(client, cookie, header: null)).StatusCode);

        var refresh = await PostRefreshAsync(client, cookie, header: "devflow-web");
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
    }

    [Fact]
    public async Task Logout_WithoutCsrfHeader_ReturnsForbidden()
    {
        var client = CreateCrossSiteClient();
        var register = await client.PostAsJsonAsync("/api/auth/register",
            new { FirstName = "X", LastName = "S", Email = $"xs-{Guid.NewGuid():N}@devflow.test", Password = "Test@123" });
        var cookie = RefreshCookie(register);

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout");
        request.Headers.Add("Cookie", cookie);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(request)).StatusCode);
    }

    [Fact]
    public async Task Cors_Preflight_FromConfiguredOrigin_IsAllowed_AndOthersAreNot()
    {
        var client = factory.WithWebHostBuilder(builder =>
                builder.UseSetting("CORS_ALLOWED_ORIGINS", "https://app.example.com"))
            .CreateClient();

        var allowed = await PreflightAsync(client, "https://app.example.com");
        Assert.Equal("https://app.example.com", allowed.Headers.GetValues("Access-Control-Allow-Origin").FirstOrDefault());

        var denied = await PreflightAsync(client, "https://evil.example.com");
        Assert.False(denied.Headers.Contains("Access-Control-Allow-Origin"));
    }

    private static Task<HttpResponseMessage> PreflightAsync(HttpClient client, string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Options, "/api/auth/login");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");
        return client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> PostRefreshAsync(HttpClient client, string cookie, string? header)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
        request.Headers.Add("Cookie", cookie);
        if (header is not null)
        {
            request.Headers.Add("X-DevFlow-Client", header);
        }

        return client.SendAsync(request);
    }

    private static string RefreshCookie(HttpResponseMessage response)
    {
        var header = response.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("devflow_refresh="));
        return header[..header.IndexOf(';')];
    }
}
