using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Repositories.Interfaces;

namespace BudgetTracker.Infrastructure.Middlewares
{
    public class JwtBlacklistMiddleware
    {
        private readonly IConfiguration _config;
        private readonly RequestDelegate _next;

        public JwtBlacklistMiddleware(
            IConfiguration config,
            RequestDelegate next)
        {
            _config = config;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? token = context.Request.Headers["Authorization"];
            if (token != null)
            {
                var tokenRepository = context.RequestServices.GetRequiredService<IAuthorizationRepository>();
                var blockedToken = await tokenRepository
                    .GetBlackListedTokenAsync(token);

                if (blockedToken != null)
                {
                    ResponseUtils.Create403Response(context, _config["Application:ErrorMessages:Revocation"]);
                    return;
                }
            }

            await _next(context);
        }
    }
}