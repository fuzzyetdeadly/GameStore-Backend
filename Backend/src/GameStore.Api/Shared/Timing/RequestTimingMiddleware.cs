using System.Diagnostics;

namespace GameStore.Api.Shared.Timing;

// This class is no longer being used, but is kept as an 
// example of what custom middleware should look like
public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = new Stopwatch();

        try
        {
            stopwatch.Start();

            await next(context);
        }
        finally
        {
            stopwatch.Stop();

            var elapsedMs = stopwatch.ElapsedMilliseconds;

            logger.LogInformation(
                "{RequestMethod} {RequestPath} completed with status {StatusCode} in {ElapsedTime}ms",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, elapsedMs
            );
        }
    }
}
