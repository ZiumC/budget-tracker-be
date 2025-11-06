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
                Email = DbSeed.ChallangeEmail.Expired.Email,
                Code = DbSeed.ChallangeEmail.Expired.ChallangeCode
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
                Email = DbSeed.ChallangeEmail.NotExpired.Email,
                Code = DbSeed.ChallangeEmail.NotExpired.ChallangeCode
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
                Email = DbSeed.ChallangeEmail.NotExpired.Email,
                Code = "000000000"
            };

            //Act
            var response = await _client.PostAsJsonAsync(
                confirmUri,
                emailChallangeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Provided code is invalid");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenCodeIsInvalid()
        {
            //Arrange
            string confirmUri = "/api/Users/confirm";
            var emailChallangeDto = new ChallangeEmailDto
            {
                Email = DbSeed.ChallangeEmail.NotExpired.Email,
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

        [Fact]
        public async Task Should_ReturnNotFound_WhenEmailNotExistInHeader()
        {
            //Arrange
            string resendUri = "/api/Users/resend";

            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("User not registered or email to confirm not found");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIsConfirmedEmai()
        {
            //Arrange
            string resendUri = "/api/Users/resend";
            _client.DefaultRequestHeaders.Add("x-email-confirm", DbSeed.User.User5.Email);
            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Code exist or email is confirmed already");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenUserNotExist()
        {
            //Arrange
            string resendUri = "/api/Users/resend";
            _client.DefaultRequestHeaders.Add("x-email-confirm", "duperLongAndExtraPassword@a.aa");
            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("User not registered or email to confirm not found");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenChallangeCodeIsNotExpired()
        {
            //Arrange
            string resendUri = "/api/Users/resend";
            _client.DefaultRequestHeaders.Add("x-email-confirm", DbSeed.ChallangeEmail.NotExpired.Email);
            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Code exist or email is confirmed already");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenChallangeCodeIsExpired()
        {
            //Arrange
            string resendUri = "/api/Users/resend";
            _client.DefaultRequestHeaders.Add("x-email-confirm", DbSeed.ChallangeEmail.Expired.Email);
            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Code exist or email is confirmed already");
        }
    }
}
