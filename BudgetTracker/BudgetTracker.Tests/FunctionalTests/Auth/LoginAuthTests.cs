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
        public async Task Should_ReturnNoContent_WhenUserHadSenabled2Fa()
        {
            //on login
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenUserHasDisabled2FaOnOtpVerify()
        {

        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenUserNotExistOnOtpVerify()
        {

        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOtpIsInvalid()
        {

        }

        [Fact]
        public async Task Should_ReturnOk_WhenUserCredentialsAreValid()
        {

        }
    }
}
