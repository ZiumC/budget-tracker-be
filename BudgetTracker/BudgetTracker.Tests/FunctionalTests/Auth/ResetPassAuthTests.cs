//using BudgetTracker.Configurations;
//using BudgetTracker.Models.Dtos.Auth;
//using BudgetTracker.Tests.FunctionalTests.Abstractions;
//using BudgetTracker.Tests.Utils.Extensions;
//using FluentAssertions;
//using Microsoft.AspNetCore.Http;
//using System.Net;
//using System.Net.Http.Json;

//namespace BudgetTracker.Tests.FunctionalTests.Auth
//{
//    public class ResetPassAuthTests : IntegrationTestBase
//    {
//        public ResetPassAuthTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
//        {
//        }

//        [Fact]
//        public async Task ResetPassword_ReturnNotFound_WhenUserNotExist()
//        {
//            //Arrange
//            string resetPasswordUri = "/api/Users/password/reset";
//            var resetPasswordRequest = new PasswordBase
//            {
//                Email = "SBEve@ww.aa",
//                Login = "AbbAAA11",
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(
//                    resetPasswordUri,
//                    resetPasswordRequest);

//            //Assert
//            response.Should().NotBeNull();
//            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

//            var responseProblem = await response.GetProblemDetailsAsync();
//            responseProblem.Should().NotBeNull();
//            responseProblem?.Title.Should().Be("Not Found");
//            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
//        }

//        [Fact]
//        public async Task ResetPassword_ReturnUnauthorized_WhenUserIsSuspended()
//        {
//            //Arrange
//            string resetPasswordUri = "/api/Users/password/reset";
//            var resetPasswordRequest = new PasswordBase
//            {
//                Email = DbSeed.User.User4.Email,
//                Login = DbSeed.User.User4.Login,
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(
//                    resetPasswordUri,
//                    resetPasswordRequest);

//            //Assert
//            response.Should().NotBeNull();
//            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

//            var responseProblem = await response.GetProblemDetailsAsync();
//            responseProblem.Should().NotBeNull();
//            responseProblem?.Title.Should().Be("Unauthorized");
//            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
//        }

//        [Fact]
//        public async Task ResetPassword_ReturnUnauthorized_WhenUserLoginNotMatch()
//        {
//            //Arrange
//            string resetPasswordUri = "/api/Users/password/reset";
//            var resetPasswordRequest = new PasswordBase
//            {
//                Email = DbSeed.User.User5.Email,
//                Login = DbSeed.User.User5.Login.ToUpper()
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(
//                    resetPasswordUri,
//                    resetPasswordRequest);

//            //Assert
//            response.Should().NotBeNull();
//            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

//            var responseProblem = await response.GetProblemDetailsAsync();
//            responseProblem.Should().NotBeNull();
//            responseProblem?.Title.Should().Be("Unauthorized");
//            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
//        }

//        [Fact]
//        public async Task ResetPassword_ReturnNoContent_WhenChallangeNotExpired()
//        {
//            //Arrange
//            string resetPasswordUri = "/api/Users/password/reset";
//            var resetPasswordRequest = new PasswordBase
//            {
//                Email = DbSeed.User.User3.Email,
//                Login = DbSeed.User.User3.Login
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(
//                    resetPasswordUri,
//                    resetPasswordRequest);

//            //Assert
//            response.Should().NotBeNull();
//            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
//        }

//        [Fact]
//        public async Task ResetPassword_ReturnBadRequest_WhenChallangeNotExpired()
//        {
//            //Arrange
//            string resetPasswordUri = "/api/Users/password/reset";
//            var resetPasswordRequest = new PasswordBase
//            {
//                Email = DbSeed.ChallangePassword.NotExpired.Email,
//                Login = DbSeed.ChallangePassword.NotExpired.Login
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(
//                    resetPasswordUri,
//                    resetPasswordRequest);

//            //Assert
//            response.Should().NotBeNull();
//            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
//        }
//    }
//}
