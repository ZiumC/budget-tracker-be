using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class UserContextMiddleware
    {
        private readonly RequestDelegate _next;

        public UserContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? userId = context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                         ?? context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                context.Items["UserId"] = userId;
            }

            await _next(context);
        }

    }
}
