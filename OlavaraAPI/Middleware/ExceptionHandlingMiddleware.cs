using System.Net;
using System.Text.Json;
using Serilog;
using Serilog.Context;

namespace OlavaraAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context)
        {
            var userId = context.User?.FindFirst("UserId")?.Value;
            var userName = context.User?.Identity?.Name;
            var ipAddress = GetClientIp(context);
            var requestPath = context.Request.Path.ToString();

            try
            {
                using (LogContext.PushProperty("UserId", userId))
                using (LogContext.PushProperty("UserName", userName))
                using (LogContext.PushProperty("RequestPath", requestPath))
                using (LogContext.PushProperty("IPAddress", ipAddress))
                using (LogContext.PushProperty("MachineName", Environment.MachineName))
                {
                    await _next(context);
                }
            }
            catch (Exception ex)
            {
                var errorId = Guid.NewGuid().ToString();

                Log.ForContext("ErrorId", errorId)
                   .ForContext("UserId", userId)
                   .ForContext("UserName", userName)
                   .ForContext("RequestPath", requestPath)
                   .ForContext("IPAddress", ipAddress)
                   .ForContext("MachineName", Environment.MachineName)
                   .Error(ex, "Unhandled exception occurred. ErrorId: {ErrorId}", errorId);

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    Success = false,
                    StatusCode = 500,
                    Message = "Something went wrong. Please contact administrator.",
                    ErrorId = errorId
                }));
            }
        }

        private static string? GetClientIp(HttpContext context)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(forwardedFor))
                return forwardedFor.Split(',')[0].Trim();

            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(realIp))
                return realIp;

            return context.Connection.RemoteIpAddress?.ToString();
        }
    }
}