using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace TmsApi.Api.Middlewares;

public class V1DeprecationMiddleware(RequestDelegate next)
{
    private static readonly DateTimeOffset SunsetDate = new(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            if (context.Request.Path.StartsWithSegments("/api/v1"))
            {
                context.Response.Headers["Deprecation"] = "true";
                context.Response.Headers["Sunset"] = SunsetDate.ToString("R");

                var path = context.Request.Path.Value;
                var v2Url = $"{context.Request.Scheme}://{context.Request.Host}{path?.Replace("/v1/", "/v2/")}";
                context.Response.Headers["Link"] = $"<{v2Url}>; rel=\"successor-version\"";
            }
            return Task.CompletedTask;
        });

        await next(context);
    }
}