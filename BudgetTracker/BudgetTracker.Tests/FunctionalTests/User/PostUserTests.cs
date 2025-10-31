using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.User
{
    public class PostUserTests : IntegrationTestBase
    {
        public PostUserTests(WebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenEmailIsInvalid()
        {
            //Arrange
            string registerUrl = "/api/Users/register";
            var registerForm = new RegisterUserDto
            {
                Email = "aaaa",
                Login = Guid.NewGuid().ToString(),
                Password = "abCd3f!"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                registerUrl,
                registerForm);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPasswordIsTooWeak()
        {
            //Arrange
            string registerUrl = "/api/Users/register";
            var registerForm = new RegisterUserDto
            {
                Email = "aaaa@aa.aa",
                Login = Guid.NewGuid().ToString(),
                Password = "thisisdummypassword"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                registerUrl,
                registerForm);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnConflict_WhenUserIsAlreadyRegistered()
        {
            //Arrange
            string registerUrl = "/api/Users/register";
            var registerForm = new RegisterUserDto
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login,
                Password = "Th!sMyS3cure"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                registerUrl,
                registerForm);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Conflict");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status409Conflict);
            responseProblem?.Message.Should().Be("Resource already exist");
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenFormIsValid()
        {
            //Arrange
            string registerUrl = "/api/Users/register";
            var registerForm = new RegisterUserDto
            {
                Email = "Test@user.pl",
                Login = "TeUsr",
                Password = "Th!sMyS3cure"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                registerUrl,
                registerForm);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnGone_WhenChallangeIsExpired()
        {
            //Arrange
            string confirmUri = "/api/Users/confirm";
            var emailChallangeDto = new ChallangeEmailDto
            {
                Email = DbSeed.Confirm.ChallangeExpired.Email,
                Code = DbSeed.Confirm.ChallangeExpired.ChallangeCode
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                confirmUri,
                emailChallangeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Gone);
        }

        [Fact]
        public async Task Should_ReturnGone_WhenChallangeIsNotExpired()
        {
            //Arrange
            string confirmUri = "/api/Users/confirm";
            var emailChallangeDto = new ChallangeEmailDto
            {
                Email = DbSeed.Confirm.ChallangeNotExpired.Email,
                Code = DbSeed.Confirm.ChallangeNotExpired.ChallangeCode
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                confirmUri,
                emailChallangeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenChallangeIsInvalid()
        {
            //Arrange
            string confirmUri = "/api/Users/confirm";
            var emailChallangeDto = new ChallangeEmailDto
            {
                Email = DbSeed.Confirm.ChallangeNotExpired.Email,
                Code = "000000000"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                confirmUri,
                emailChallangeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenCodeIsInvalid()
        {
            //Arrange
            string confirmUri = "/api/Users/confirm";
            var emailChallangeDto = new ChallangeEmailDto
            {
                Email = DbSeed.Confirm.ChallangeNotExpired.Email,
                Code = "0o0-000-0"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                confirmUri,
                emailChallangeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }
    }
}
