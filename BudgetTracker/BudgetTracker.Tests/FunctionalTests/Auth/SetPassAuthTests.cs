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
//    public class SetPassAuthTests : IntegrationTestBase
//    {
//        public SetPassAuthTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
//        {
//        }

//        [Fact]
//        public async Task Should_ReturnOk_WhenUserResetsAndSetNewPassword()
//        {
//            //Arrange
//            string setPassUri = "/api/Users/password/set";
//            string loginUri = "/api/Auth/login";
//            var password = new SetPasswordDto
//            {
//                Login = DbSeed.ChallangePassword.NotExpired.Login,
//                Email = DbSeed.ChallangePassword.NotExpired.Email,
//                NewPassword = "aaaAA1@!1",
//                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
//            };
//            var loginCreditionals = new LoginDto
//            {
//                EmailOrLogin = password.Login,
//                Password = password.NewPassword
//            };

//            //Act
//            var setPassResponse = await _client
//                .PostAsJsonAsync(setPassUri, password);
//            var loginResponse = await _client
//                .PostAsJsonAsync(loginUri, loginCreditionals);

//            //Assert
//            setPassResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
//            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
//        }

//        [Fact]
//        public async Task Should_ReturnGone_WhenChallangeExpired()
//        {
//            //Arrange
//            string setPassUri = "/api/Users/password/set";
//            var password = new SetPasswordDto
//            {
//                Login = DbSeed.ChallangePassword.Expired.Login,
//                Email = DbSeed.ChallangePassword.Expired.Email,
//                NewPassword = "aaaAA1@!1",
//                ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(setPassUri, password);

//            //Assert
//            response.StatusCode.Should().Be(HttpStatusCode.Gone);
//            var responseProblem = await response.GetProblemDetailsAsync();

//            responseProblem.Should().NotBeNull();
//            responseProblem?.Title.Should().Be("Gone");
//            responseProblem?.StatusCode.Should().Be(StatusCodes.Status410Gone);
//            responseProblem?.Message.Should().Be("Temporaty password has expired");
//        }

//        [Fact]
//        public async Task Should_ReturnNotFound_WhenChallangeNotFound()
//        {
//            //Arrange
//            string setPassUri = "/api/Users/password/set";
//            var password = new SetPasswordDto
//            {
//                Login = "abby1",
//                Email = "grabby@aa.aa",
//                NewPassword = "aaaAA1@!1",
//                ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(setPassUri, password);

//            //Assert
//            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
//            var responseProblem = await response.GetProblemDetailsAsync();

//            responseProblem.Should().NotBeNull();
//            responseProblem?.Title.Should().Be("Not Found");
//            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
//            responseProblem?.Message.Should().Be("User or temporaty password not found");
//        }

//        [Fact]
//        public async Task Should_ReturnUnauthorized_WhenChallangePasswordIsInvalid()
//        {
//            //Arrange
//            string setPassUri = "/api/Users/password/set";
//            var password = new SetPasswordDto
//            {
//                Login = DbSeed.ChallangePassword.NotExpired.Login,
//                Email = DbSeed.ChallangePassword.NotExpired.Email,
//                NewPassword = "aaaAA11!",
//                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword.ToUpper()
//            };

//            //Act
//            var response = await _client
//                .PostAsJsonAsync(setPassUri, password);

//            //Assert
//            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
//            var responseProblem = await response.GetProblemDetailsAsync();

//            responseProblem.Should().NotBeNull();
//            responseProblem?.Title.Should().Be("Unauthorized");
//            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
//            responseProblem?.Message.Should().Be("User email, login or temporaty password is invalid");
//        }
//    }
//}
