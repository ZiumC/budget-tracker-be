using BudgetTracker.Configurations;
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
    public class LogintAuthTests : IntegrationTestBase
    {
        public LogintAuthTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnOk_WhenLoginCreditionalsAreValid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Login,
                Password = DbSeed.User.User1.Password
            };

            //Act
            var response = await _client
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
                EmailOrLogin = DbSeed.User.User1.Login.ToUpper(),
                Password = DbSeed.User.User1.Password.ToUpper()
            };

            //Act
            var response = await _client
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
                EmailOrLogin = Guid.NewGuid().ToString(),
                Password = DbSeed.User.User1.Password.ToUpper()
            };

            //Act
            var response = await _client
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
            var response = await _client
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
                EmailOrLogin = DbSeed.User.User2.Login,
                Password = DbSeed.User.User2.Password.ToUpper()
            };

            //Act
            for (int i = 0; i < 4; i++)
            {
                await _client.PostAsJsonAsync(loginUri, loginCreditionals);
            }

            var response = await _client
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
    }
}
