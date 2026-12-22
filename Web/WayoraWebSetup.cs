using System.Data.Common;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.StaticFiles;
using Wayora.Services;

namespace Wayora.Web;

/// <summary>
/// Shared web settings: controllers, rate limiting, error handling, security headers and static pages.
/// Program.cs calls these two methods.
/// </summary>
public static class WayoraWebSetup
{
    public static IServiceCollection AddWayoraWeb(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddScoped<WayoraRepository>();

        // at most 10 contact messages per minute from the same address
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("contact", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.ContentType = "application/json";
                await context.HttpContext.Response.WriteAsync(
                    "{\"success\":false,\"error\":\"Too many messages. Please wait a minute and try again.\"}", token);
            };
        });
        return services;
    }

    public static WebApplication UseWayoraWeb(this WebApplication app)
    {
        // any unexpected error becomes a friendly JSON message (details stay in the server log)
        app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
        {
            var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            string message = error is DbException || error?.GetType().Name.Contains("Sql") == true
                || error?.GetType().Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true
                ? "The database is not available. Make sure SQL Server (LocalDB) is installed, then restart the project."
                : "Something went wrong on the server.";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { success = false, error = message }));
        }));

        // basic security headers for every answer
        app.Use(async (context, next) =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            await next();
        });

        // wwwroot: index.html is the start page; .xsd files are served as XML
        var types = new FileExtensionContentTypeProvider();
        types.Mappings[".xsd"] = "application/xml";
        app.UseDefaultFiles();
        app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = types });

        app.UseRateLimiter();
        app.MapControllers();
        return app;
    }
}
