using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Auth
{
    public class RefreshAuthTests : IntegrationTestBase
    {
        private readonly HttpClient _httpClient;
        public RefreshAuthTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
        {
            _httpClient = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnForbidden_WhenAccessTokenIsInvalid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string refreshUri = "/api/Auth/jwt/refresh";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Email,
                Password = DbSeed.User.User1.Password,
            };

            //Act
            var loginResponse = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);
            var token = await loginResponse.GetTokenAsync();

            var jwtDto = new JwtDto
            {
                AccessToken = token!.AccessToken.ToString().Remove(token.AccessToken.Length / 2),
                RefreshToken = token.RefreshToken.ToString(),
                Expires = 0
            };

            var request = new HttpRequestMessage(HttpMethod.Post, refreshUri);
            request.Headers.Add(
                "Cookie",
                $"AccessToken={jwtDto.AccessToken}");
            var refreshResponse = await _httpClient.SendAsync(request);

            //Assert
            refreshResponse.Should().NotBeNull();
            refreshResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Should_ReturnForbidden_WhenRefreshTokenIsInvalid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string refreshUri = "/api/Auth/jwt/refresh";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Email,
                Password = DbSeed.User.User1.Password,
            };


            //Act
            var loginResponse = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            var token = await loginResponse.GetTokenAsync();
            var jwtDto = new JwtDto
            {
                AccessToken = token!.AccessToken.ToString(),
                RefreshToken = token.RefreshToken.ToString().Remove(token.RefreshToken.Length / 2),
                Expires = 0
            };

            var request = new HttpRequestMessage(HttpMethod.Post, refreshUri);
            request.Headers.Add(
                "Cookie",
                $"AccessToken={jwtDto.AccessToken}; RefreshToken={jwtDto.RefreshToken}");
            var refreshResponse = await _httpClient.SendAsync(request);

            //_httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            //"Bearer",
            //token.AccessToken);

            //var refreshResponse = await _httpClient
            //    .PostAsJsonAsync(refreshUri, jwtDto);

            //_httpClient.DefaultRequestHeaders.Authorization = null;

            //Assert
            refreshResponse.Should().NotBeNull();
            refreshResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await refreshResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Token is broken or invalid");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenTokensAreValid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string refreshUri = "/api/Auth/jwt/refresh";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Email,
                Password = DbSeed.User.User1.Password,
            };

            //Act
            var loginResponse = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            var token = await loginResponse.GetTokenAsync();
            var jwtDto = new JwtDto
            {
                AccessToken = token!.AccessToken.ToString(),
                RefreshToken = token.RefreshToken.ToString(),
                Expires = 0
            };

            var request = new HttpRequestMessage(HttpMethod.Post, refreshUri);
            request.Headers.Add(
                "Cookie",
                $"AccessToken={jwtDto.AccessToken}; RefreshToken={jwtDto.RefreshToken}");
            var refreshResponse = await _httpClient.SendAsync(request);

            //Assert
            refreshResponse.Should().NotBeNull();
            refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
