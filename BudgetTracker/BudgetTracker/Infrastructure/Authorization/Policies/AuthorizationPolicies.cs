using BudgetTracker.Infrastructure.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace BudgetTracker.Infrastructure.Authorization.Policies
{
    public static class AuthorizationPolicies
    {
        public const string EmailVerified = "EmailVerified";

        public static void AddPolicies(AuthorizationOptions options)
        {
            options.AddPolicy(EmailVerified, policy =>
                policy.Requirements.Add(new EmailVerifiedRequirement()));
        }
    }
}
