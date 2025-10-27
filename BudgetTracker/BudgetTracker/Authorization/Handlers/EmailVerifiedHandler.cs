using BudgetTracker.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace BudgetTracker.Authorization.Handlers
{
    public class EmailVerifiedHandler : AuthorizationHandler<EmailVerifiedRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            EmailVerifiedRequirement requirement)
        {
            var claim = context.User.FindFirst("email_verified");

            if (claim != null && bool.TryParse(claim.Value, out var isVerified) && isVerified)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
