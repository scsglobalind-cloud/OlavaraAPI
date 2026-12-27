using OlavaraAPI.Application.Admin.DTOs.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Repositories.Audit;
using OlavaraAPI.Application.Admin.Interfaces.Services.Audit;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace OlavaraAPI.Middleware
{
    public class AuditMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuditService auditService)
        {
            // TODO: IAuditService mein methods banane ke baad request logging yahan add karein
            await _next(context);
        }

        private static string GetClientIp(HttpContext context)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(forwardedFor))
                return forwardedFor.Split(',')[0].Trim();

            var ip = context.Connection.RemoteIpAddress?.ToString();

            return ip == "::1" ? "127.0.0.1" : ip ?? string.Empty;
        }

        private static string GetDevice(HttpContext context)
        {
            var userAgent = context.Request.Headers["User-Agent"].ToString();

            if (string.IsNullOrWhiteSpace(userAgent))
                return "Unknown";

            if (userAgent.Contains("Mobile", StringComparison.OrdinalIgnoreCase) ||
                userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase) ||
                userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase))
                return "Mobile";

            return "Web";
        }

        private static string MaskSensitiveData(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            input = Regex.Replace(
                input,
                "(?i)(\"password\"\\s*:\\s*\")([^\"]+)(\")",
                "$1******$3");

            input = Regex.Replace(
                input,
                "(?i)(\"token\"\\s*:\\s*\")([^\"]+)(\")",
                "$1******$3");

            input = Regex.Replace(
                input,
                "(?i)(\"otp\"\\s*:\\s*\")([^\"]+)(\")",
                "$1******$3");

            return input;
        }
    }
}
