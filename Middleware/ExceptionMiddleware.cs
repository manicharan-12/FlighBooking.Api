using System.Net;
using System.Text.Json;

namespace FlightBooking.Api.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var correlationId = Guid.NewGuid().ToString("N");
            logger.LogError(ex, "Unhandled exception. CorrelationId={CorrelationId}", correlationId);
            await WriteProblemAsync(context, ex, correlationId);
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, Exception ex, string correlationId)
    {
        var status = ex switch
        {
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            InvalidOperationException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };

        var problem = new
        {
            type = "about:blank",
            title = ex.GetType().Name,
            status,
            detail = ex.Message,
            instance = context.Request.Path,
            correlationId
        };

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        var json = JsonSerializer.Serialize(problem);
        await context.Response.WriteAsync(json);
    }
}
