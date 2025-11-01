using BudgetTracker.Services.AuthServices;
using BudgetTracker.Services.AuthServices.Interfaces;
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

        public async Task InvokeAsync(HttpContext context, ICurrentUserService currentUserService)
        {
            string? userId = null;
            var principal = context.User;
            bool isAuthenticated = principal?.Identity?.IsAuthenticated == true;

            if (isAuthenticated)
            {
                userId = context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            }

            if (!string.IsNullOrEmpty(userId))
            {
                if (currentUserService is CurrentUserService impl)
                {
                    impl.SetUser(userId, isAuthenticated);
                }
            }

            await _next(context);
        }

    }
}
