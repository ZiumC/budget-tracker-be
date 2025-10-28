using BudgetTracker.Infrastructure.Authorization.Handlers;
using BudgetTracker.Infrastructure.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BudgetTracker.Tests.UnitTests.Authorization.Handlers
{
    public class EmailVerifiedHandlerTests
    {
        [Fact]
        public async Task HandleRequirementAsync_ShouldSucceed_WhenEmailIsVerified()
        {
            // Arrange
            var requirement = new EmailVerifiedRequirement();
            var handler = new EmailVerifiedHandler();

            var claims = new[] { new Claim("email_verified", "true") };
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"));

            var context = new AuthorizationHandlerContext(
                new[] { requirement }, user, null);

            // Act
            await handler.HandleAsync(context);

            // Assert
            Assert.True(context.HasSucceeded);
        }

        [Fact]
        public async Task HandleRequirementAsync_ShouldFail_WhenEmailIsNotVerified()
        {
            // Arrange
            var requirement = new EmailVerifiedRequirement();
            var handler = new EmailVerifiedHandler();

            var claims = new[] { new Claim("email_verified", "false") };
            var user = new ClaimsPrincipal(new ClaimsIdentity(claims, "mock"));

            var context = new AuthorizationHandlerContext(
                new[] { requirement }, user, null);

            // Act
            await handler.HandleAsync(context);

            // Assert
            Assert.False(context.HasSucceeded);
        }

        [Fact]
        public async Task HandleRequirementAsync_ShouldFail_WhenClaimIsMissing()
        {
            // Arrange
            var requirement = new EmailVerifiedRequirement();
            var handler = new EmailVerifiedHandler();

            var user = new ClaimsPrincipal(new ClaimsIdentity());

            var context = new AuthorizationHandlerContext(
                new[] { requirement }, user, null);

            // Act
            await handler.HandleAsync(context);

            // Assert
            Assert.False(context.HasSucceeded);
        }
    }
}
