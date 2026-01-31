// Infra/Middleware/RequestTimingMiddleware.cs
using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next; _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path.ToString();

        try
        {
            await _next(context);
            sw.Stop();

            var status = context.Response?.StatusCode ?? 0;
            var endpoint = context.GetEndpoint();
            var route = endpoint is RouteEndpoint re ? re.RoutePattern.RawText : path;

            _logger.LogInformation(
                "http_request_completed method={Method} route={Route} path={Path} status={Status} duration_ms={Duration} trace_id={TraceId}",
                method, route, path, status, sw.ElapsedMilliseconds, context.TraceIdentifier);
        }
        catch (Exception ex)
        {
            sw.Stop();
            _logger.LogError(ex,
                "http_request_failed method={Method} path={Path} duration_ms={Duration} trace_id={TraceId}",
                method, path, sw.ElapsedMilliseconds, context.TraceIdentifier);
            throw;
        }
    }
}
