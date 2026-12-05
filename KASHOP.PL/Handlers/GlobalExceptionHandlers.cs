using Microsoft.AspNetCore.Diagnostics;

namespace KASHOP.PL.Handlers
{
    public class GlobalExceptionHandlers : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandlers> _logger;
        public GlobalExceptionHandlers(ILogger<GlobalExceptionHandlers> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "unceptected error occured on {Method} {Path}" , httpContext.Request.Method,httpContext.Request.Path);
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(new { errors = new[] { "an unceptected error occurred , please try again letter" }, cancellationToken });
        return true;
        }
    }


}
