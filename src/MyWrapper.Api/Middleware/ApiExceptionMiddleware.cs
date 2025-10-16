using MyWrapper.Shared;

namespace MyWrapper.Api.Middleware;
public class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;

    public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            var correlationId = ctx.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
            _logger.LogError(ex, "Unhandled exception, corr {CorrelationId}", correlationId);

            var problem = new ApiProblemDetails
            {
                Title = "Internal server error",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError,
                Code = ErrorCodes.BadRequest,
                CorrelationId = correlationId
            };
            ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            ctx.Response.ContentType = "application/problem+json";
            await ctx.Response.WriteAsJsonAsync(problem);
        }
    }
}
