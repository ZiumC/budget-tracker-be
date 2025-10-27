using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Requests.Utils;
using Microsoft.EntityFrameworkCore;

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
                var databaseContext = context.RequestServices.GetRequiredService<TokenDbContext>();
                var blockedToken = await databaseContext.JwtToken
                    .Where(t => token.Contains(t.AccessToken))
                    .FirstOrDefaultAsync();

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