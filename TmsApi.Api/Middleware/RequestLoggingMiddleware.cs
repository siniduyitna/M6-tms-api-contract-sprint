namespace TmsApi.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var route = context.Request.Path;
        var method = context.Request.Method;
        _logger.LogInformation("TMS API call: {Method} {Route}", method, route);

        await _next(context);
    }
}