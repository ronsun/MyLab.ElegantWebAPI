using MoreNet.Foundation.Conventions;
using MyLab.ElegantWebAPI.ApiGateway.Constants;

namespace MyLab.ElegantWebAPI.ApiGateway.Middlewares;

/// <summary>
/// Catches unhandled exceptions thrown by subsequent middleware and endpoints, logs them and responds with a 500 <see cref="ApiResponse"/>.
/// Register it first in the pipeline so it covers all subsequent middleware and endpoints.
/// </summary>
public sealed class GlobalExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionHandlingMiddleware> logger)
{
    /// <summary>
    /// Invokes the next middleware and handles any unhandled exception it throws.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError($"{exception}");

            // Do not return the exception message to avoid leaking internals; the details are in the log.
            var problemDetails = new ApiResponse(ApiResponseStatus.UnexpectedException);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
