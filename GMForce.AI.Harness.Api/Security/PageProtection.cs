using Microsoft.AspNetCore.Antiforgery;

namespace GMForce.AI.Harness.Api.Security;

/// <summary>The page has no login, so another site open in the same browser must not be able to press its buttons.</summary>
internal sealed class PageProtection(RequestDelegate next, ICsrfProtection protection)
{
    private const string ContentPolicy = "default-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";

    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!(await protection.ValidateAsync(context)).IsAllowed)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        context.Response.Headers.ContentSecurityPolicy = ContentPolicy;
        context.Response.Headers.XContentTypeOptions = "nosniff";
        await next(context);
    }
}
