using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Auth
{
    public class RefreshAuthTests : AuthIntegrationTestBase
    {
        private readonly HttpClient _httpClient;
        public RefreshAuthTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            _httpClient = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnForbidden_WhenAccessTokenIsInvalid()
        {
            //Arrange
            string refreshUri = "/api/Auth/refresh";
            var jwtDto = new JwtDto
            {
                AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJjN2NmOTI4Yy1hYzUzLTQyNTgtODU0ZS1hYWI3YWM4NzlhODUiLCJlbWFpbCI6InRlM0B0ZXN0LnBsIi",
                RefreshToken = "gUAQsT5n5kWJ9V0WTDPcov56BY2NuXnvcY2woLD5WB7/RW4KHcbzeVhjjuUsOOG2Irra1dA2WxKX/W0+wDGOdE+auvFX5eNRBK7hGr2xM1GVq6iZcwR/R9erRuyPiHby7YVExQ88gDI7aH4bB7CVZaVTV1dwerDVGo+0Mr17BCNXFCrQsRpNJ8fXSsQbUk0zEitfKj6qjOH3t8B9gDjIKBOqVpP65DDFnLZd5x9rE0QuulmLtSWeOBdkRKG5mvy3r8nK4TKsPBKvYnA54b5edGYHddH9qBBG7Fs/LmSQbp1iztFyjRE2FCT1aWefxCNIuOeTIJG8brHaiXTI2i1UmKw2i+mK6wPalM4me9JAxwLhcqitJiEbV4ubHypGE8jlZ2otGrWQY38GPlw6MNL6yXlyL26BGZcAPvWzI02tH3W/R+ULcq6xCX0TtJiplTjRXWxtO6U3QK8TqTXnkCxdkoq6NvG9NOrQb/BsYCm8XgYxluFpGgtfAvDYdMgclaBtC1QTmmmQyX+NAucFEkXOASWhVyPkv+Z1np4LtqlOYJOa3b3ypvoR0CpqPqbtifXHzm/Lah6A+l2pkS/WhOjhuqVV9OEPYqX5rvNfzZKgW6oVM4Tfh1FlicjZQ2xxwZjFBdRltSxmsNHRqbxP4i5t199fJ5rcjyX5rRUGNDm02Ek=",
                Expires = 0
            };

            //Act
            var response = await _httpClient
                .PostAsJsonAsync(refreshUri, jwtDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("Token is broken or invalid");
        }
    }
}
