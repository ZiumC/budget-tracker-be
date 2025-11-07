using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using OtpNet;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Auth
{
    public class LoginAuthTests : IntegrationTestBase
    {
        private readonly HttpClient _httpClient;
        public LoginAuthTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
        {
            _httpClient = factory.CreateClient();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenLoginCreditionalsAreValidBut2FaIsDisabled()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User8.Login,
                Password = DbSeed.User.User8.Password
            };

            //Act
            var response = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.GetTokenAsync();
            result!.AccessToken.Should().NotBeNullOrEmpty();
            result!.RefreshToken.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenLoginCreditionalsAreInvalid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User10.Login.ToUpper(),
                Password = DbSeed.User.User10.Password.ToUpper()
            };

            //Act
            var response = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenUserNotExist()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = "MyTY@wp.pl",
                Password = DbSeed.User.User5.Password.ToUpper()
            };

            //Act
            var response = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenLoginCreditionalsAreValidButUserIsSuspended()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User4.Login,
                Password = DbSeed.User.User4.Password
            };

            //Act
            var response = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Contain("Your account is suspended");
        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenUserExistButBrutForceLogin()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User7.Login,
                Password = DbSeed.User.User7.Password.ToUpper()
            };

            //Act
            for (int i = 0; i < 4; i++)
            {
                await _httpClient.PostAsJsonAsync(loginUri, loginCreditionals);
            }

            var response = await _httpClient
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Contain("Your account is suspended");
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenUserHasEenabled2Fa()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string enroll2faUri = "/api/Auth/2fa/enroll";
            string enable2faUri = "/api/Auth/2fa/enable";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User11.Login,
                Password = DbSeed.User.User11.Password,
            };

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUri, loginCreditionals);
            var token = await loginResponse.GetTokenAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                token!.AccessToken);

            var enrollResponse = await _client
                .PostAsJsonAsync(enroll2faUri, "");

            var otpAuth = await enrollResponse.GetOtpAuthAsync();
            var secretBytes = Base32Encoding.ToBytes(otpAuth!.Secret);
            var totp = new Totp(secretBytes);
            var code = totp.ComputeTotp();

            var enableResponse = await _client
                .PostAsJsonAsync($"{enable2faUri}?code={code}", "");

            _client.DefaultRequestHeaders.Authorization = null;

            var login2FaResponse = await _client
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            login2FaResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
