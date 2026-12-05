using Application.Services.Users;
using System.Security.Claims;

namespace Api.Middleware;

/// <summary>
/// Runs after JWT authentication. On every authenticated request:
/// - extracts Auth0 claims (sub, email, name, picture)
/// - upserts the local user record (create on first login, update last login on subsequent calls)
/// - adds the local user Id as a claim so downstream handlers can use it
/// </summary>
public sealed class UserProvisioningMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserProvisioningService provisioningService)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var sub = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? context.User.FindFirstValue("sub");

            if (!string.IsNullOrEmpty(sub))
            {
                var email = context.User.FindFirstValue(ClaimTypes.Email)
                         ?? context.User.FindFirstValue("https://documentanalyzer.com/email")
                         ?? string.Empty;

                var emailVerified = string.Equals(
                    context.User.FindFirstValue("email_verified"), "true",
                    StringComparison.OrdinalIgnoreCase);

                var fullName = context.User.FindFirstValue("name")
                            ?? context.User.FindFirstValue(ClaimTypes.Name)
                            ?? string.Empty;

                var avatar = context.User.FindFirstValue("picture");

                // Auth0 sub format: "provider|id"  e.g. "google-oauth2|123"
                var provider = sub.Contains('|') ? sub[..sub.IndexOf('|')] : "auth0";

                var localUserId = await provisioningService.ProvisionAsync(
                    sub, provider, email, emailVerified, fullName, avatar,
                    context.RequestAborted);

                // Append local user Id as a claim for downstream use
                var identity = (ClaimsIdentity)context.User.Identity;
                identity.AddClaim(new Claim("local_user_id", localUserId.ToString()));
            }
        }

        await next(context);
    }
}
