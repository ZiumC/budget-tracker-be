using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.User
{
    public class GetUserTests : IntegrationTestBase
    {
        public GetUserTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnSuccess_WhenUserExist()
        {
            //Arrange
            string getUserProfileUri = "/api/Users/profile";

            //Act
            var response = await _client.GetAsync(getUserProfileUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var userProfile = await response.GetUserProfile();
        }
    }
}
