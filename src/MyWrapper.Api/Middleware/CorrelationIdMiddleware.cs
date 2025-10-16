using Microsoft.Extensions.Primitives;
using Serilog.Context;

namespace MyWrapper.Api.Middleware;
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    public const string HeaderName = "x-correlation-id";

    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        string correlationId = null!;
        if (context.Request.Headers.TryGetValue(HeaderName, out var vals) && !StringValues.IsNullOrEmpty(vals))
        {
            correlationId = vals.First();
        }
        else
        {
            correlationId = Guid.NewGuid().ToString("N");
            context.Request.Headers[HeaderName] = correlationId;
        }

        context.Items["CorrelationId"] = correlationId;
        context.Response.Headers[HeaderName] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await _next(context);
        }
    }
}
