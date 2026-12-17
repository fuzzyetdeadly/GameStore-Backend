using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace GameStore.Api.Shared.ErrorHandling;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception, 
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId;

        // Log proper error message with trace id
        logger.LogError(exception, 
            "Could not process a request on machine {MachineName}. TraceId: {TraceId}",
            Environment.MachineName, traceId);

        // Modify response to include problem details
        // ExecuteAsync handles writing of problem details to the response
        await Results.Problem(
            title: "An error occurred while processing your request",
            statusCode: StatusCodes.Status500InternalServerError,
            extensions: new Dictionary<string, object?>()
            {
                {"traceId", traceId.ToString()}
            }
        ).ExecuteAsync(httpContext);

        // Returning true means no further handling is required by other middleware components
        // False means exception here will be exposed to other components in pipeline 
        // for further handling.
        return true;
    }
}
