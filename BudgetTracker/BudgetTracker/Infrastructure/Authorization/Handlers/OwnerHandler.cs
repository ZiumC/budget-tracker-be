using BudgetTracker.Infrastructure.Authorization.Requirements;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace BudgetTracker.Infrastructure.Authorization.Handlers
{
    public class OwnerHandler : AuthorizationHandler<OwnerRequirement, OwnedEntity>
    {
        private readonly ICurrentUserService _currentUser;

        public OwnerHandler(ICurrentUserService currentUser)
        {
            _currentUser = currentUser;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OwnerRequirement requirement,
            OwnedEntity resource)
        {
            if (!_currentUser.IsAuthenticated)
            {
                return Task.CompletedTask;
            }

            if (resource == null)
            {
                return Task.CompletedTask;
            }
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return Task.CompletedTask;
            }

            if (resource.OwnerId == Guid.Parse(userId))
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
