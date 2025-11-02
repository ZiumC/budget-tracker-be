using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Auth
{
    public class RevoceAuthTests : AuthIntegrationTestBase
    {
        private readonly HttpClient _httpClient;
        public RevoceAuthTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            _httpClient = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenUserSendTokenInHeader()
        {
            //Arrange
            string revoceUri = "/api/Auth/jwt/revocation";
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User5.Login,
                Password = DbSeed.User.User5.Password
            };
            var loginResponse = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);
            var tokens = await loginResponse.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                tokens!.AccessToken);

            //Act
            var response = await _httpClient.PostAsJsonAsync(revoceUri, "");
            _httpClient.DefaultRequestHeaders.Authorization = null;

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenUserDoNotSendToken()
        {
            //Arrange
            string revoceUri = "/api/Auth/jwt/revocation";
            _httpClient.DefaultRequestHeaders.Authorization = null;

            //Act
            var response = await _httpClient.PostAsJsonAsync(revoceUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Bearer token in request not found");
        }

        [Fact]
        public async Task Should_ReturnForbidden_WhenTokenIsRevoced()
        {
            //Arrange
            string revoceUri = "/api/Auth/jwt/revocation";
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User5.Login,
                Password = DbSeed.User.User5.Password
            };
            var loginResponse = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);
            var tokens = await loginResponse.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                tokens!.AccessToken);
            await _httpClient.PostAsJsonAsync(revoceUri, "");

            //Act
            var response = await _httpClient.PostAsJsonAsync(revoceUri, "");
            _httpClient.DefaultRequestHeaders.Authorization = null;

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Forbidden");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            responseProblem?.Message.Should().Be("Token is revoced");
        }

    }
}
