using DevFlow.Application.Authentication.Commands.Login;
using DevFlow.Application.Authentication.Commands.Refresh;
using DevFlow.Application.Authentication.Commands.Register;
using DevFlow.Application.Authentication.Common;
using DevFlow.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DevFlow.API.Controllers;

/// <summary>
/// Access tokens are returned in the body (the SPA keeps them in memory only); refresh tokens are set as an
/// HttpOnly cookie scoped to /api/auth so scripts can never read them. SameSite is Strict by default;
/// with <c>Cookies:CrossSite=true</c> (Vercel → Render split hosting) it becomes None+Secure and the
/// cookie-authenticated endpoints additionally require a custom header as CSRF protection.
/// The strict per-IP "auth" rate limit applies only to credential endpoints (login/register); refresh runs on
/// every page load and in every tab, so it uses the normal global limit to avoid signing users out.
/// </summary>
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController(ISender sender, IRefreshTokenService refreshTokens, IConfiguration configuration) : BaseApiController
{
    public const string RefreshCookieName = "devflow_refresh";
    private const string RefreshCookiePath = "/api/auth";

    /// <summary>Custom header the SPA must send on cookie-authenticated calls (CSRF defense in cross-site mode).</summary>
    public const string CrossSiteHeaderName = "X-DevFlow-Client";
    public const string CrossSiteHeaderValue = "devflow-web";

    private bool CrossSiteCookies => configuration.GetValue<bool>("Cookies:CrossSite");

    [HttpPost("register")]
    [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new RegisterCommand(request.FirstName, request.LastName, request.Email, request.Password), ct);
        return Ok(Respond(result));
    }

    [HttpPost("login")]
    [EnableRateLimiting(RateLimitingExtensions.AuthPolicy)]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await sender.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(Respond(result));
    }

    /// <summary>Exchanges the refresh cookie for a new access token (and rotates the cookie).</summary>
    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken ct)
    {
        if (!HasCrossSiteProtection())
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var token = Request.Cookies[RefreshCookieName];
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }

        try
        {
            var result = await sender.Send(new RefreshTokenCommand(token), ct);
            return Ok(Respond(result));
        }
        catch (Application.Common.Exceptions.InvalidCredentialsException)
        {
            ClearRefreshCookie();
            return Unauthorized();
        }
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        if (!HasCrossSiteProtection())
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        var token = Request.Cookies[RefreshCookieName];
        if (!string.IsNullOrEmpty(token))
        {
            await refreshTokens.RevokeAsync(token, ct);
        }

        ClearRefreshCookie();
        return NoContent();
    }

    private AuthResponse Respond(AuthenticationResult result)
    {
        Response.Cookies.Append(RefreshCookieName, result.RefreshToken, CreateRefreshCookieOptions(result.RefreshTokenExpiresAtUtc));

        return new AuthResponse(result.UserId, result.FirstName, result.LastName, result.Email, result.Roles, result.Token, result.ExpiresAtUtc);
    }

    private void ClearRefreshCookie() =>
        Response.Cookies.Delete(RefreshCookieName, CreateRefreshCookieOptions(expires: null));

    private CookieOptions CreateRefreshCookieOptions(DateTime? expires)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            // SameSite=None requires Secure; in cross-site mode always send Secure (HTTPS-only deployments).
            Secure = CrossSiteCookies || Request.IsHttps,
            SameSite = CrossSiteCookies ? SameSiteMode.None : SameSiteMode.Strict,
            Path = RefreshCookiePath,
            IsEssential = true,
        };
        if (expires.HasValue)
        {
            options.Expires = expires;
        }

        return options;
    }

    /// <summary>
    /// In cross-site mode the refresh cookie rides cross-origin POSTs, so require a custom header:
    /// a cross-site HTML form cannot set one (and a CORS preflight would fail), which blocks CSRF.
    /// Same-site mode relies on SameSite=Strict instead.
    /// </summary>
    private bool HasCrossSiteProtection() =>
        !CrossSiteCookies
        || string.Equals(Request.Headers[CrossSiteHeaderName].ToString(), CrossSiteHeaderValue, StringComparison.Ordinal);
}

public sealed record AuthResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    IReadOnlyCollection<string> Roles,
    string Token,
    DateTime ExpiresAtUtc);
