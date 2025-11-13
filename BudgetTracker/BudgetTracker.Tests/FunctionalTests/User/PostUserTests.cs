using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.User
{
    public class PostUserTests : IntegrationTestBase
    {
        public PostUserTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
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
            responseProblem?.Message.Should().Be("Adres email or login already registered");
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
            string confirmUri = "/api/Users/email/confirm";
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
            string confirmUri = "/api/Users/email/confirm";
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
            string confirmUri = "/api/Users/email/confirm";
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
            responseProblem?.Message.Should().Be("Code is invalid - email was not confirmed");
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenCodeIsInvalid()
        {
            //Arrange
            string confirmUri = "/api/Users/email/confirm";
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
            string resendUri = "/api/Users/email/resend";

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
            string resendUri = "/api/Users/email/resend";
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
            responseProblem?.Message.Should().Be("Email is confirmed already");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenUserNotExist()
        {
            //Arrange
            string resendUri = "/api/Users/email/resend";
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
        public async Task Should_ReturnBadRequest_WhenLockIsActive()
        {
            //Arrange
            string registerUri = "/api/Users/register";
            string resendUri = "/api/Users/email/resend";
            var registrationForm = new RegisterUserDto
            {
                Email = "testEmail@aa.aaa",
                Login = "teEmail",
                Password = "aaaAAA11!"
            };
            _client.DefaultRequestHeaders.Add("x-email-confirm", registrationForm.Email);

            //Act
            var registerResponse = await _client
                .PostAsJsonAsync(registerUri, registrationForm);

            var resendReposne = await _client
                .PostAsJsonAsync(resendUri, "");

            //Assert
            resendReposne.Should().NotBeNull();
            registerResponse.Should().NotBeNull();
            resendReposne.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            registerResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            var responseProblem = await resendReposne.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Contain("Unable to resend code, wait untill");
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenChallangeCodeIsExpired()
        {
            //Arrange
            string resendUri = "/api/Users/email/resend";
            _client.DefaultRequestHeaders.Add("x-email-confirm", DbSeed.ChallangeEmail.Expired.Email);
            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenUserResetsAndSetNewPassword()
        {
            //Arrange
            string setPassUri = "/api/Users/password/set";
            string loginUri = "/api/Auth/login";
            var password = new SetPasswordDto
            {
                Login = DbSeed.ChallangePassword.NotExpired.Login,
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                NewPassword = "aaaAA1@!1",
                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
            };
            var loginCreditionals = new LoginDto
            {
                EmailOrLogin = password.Login,
                Password = password.NewPassword
            };

            //Act
            var setPassResponse = await _client
                .PostAsJsonAsync(setPassUri, password);
            var loginResponse = await _client
                .PostAsJsonAsync(loginUri, loginCreditionals);

            //Assert
            setPassResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Should_ReturnGone_WhenChallangeExpired()
        {
            //Arrange
            string setPassUri = "/api/Users/password/set";
            var password = new SetPasswordDto
            {
                Login = DbSeed.ChallangePassword.Expired.Login,
                Email = DbSeed.ChallangePassword.Expired.Email,
                NewPassword = "aaaAA1@!1",
                ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(setPassUri, password);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.Gone);
            var responseProblem = await response.GetProblemDetailsAsync();

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Gone");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status410Gone);
            responseProblem?.Message.Should().Be("Temporaty password has expired");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenChallangeNotFound()
        {
            //Arrange
            string setPassUri = "/api/Users/password/set";
            var password = new SetPasswordDto
            {
                Login = "abby1",
                Email = "grabby@aa.aa",
                NewPassword = "aaaAA1@!1",
                ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(setPassUri, password);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var responseProblem = await response.GetProblemDetailsAsync();

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("User or temporaty password not found");
        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenChallangePasswordIsInvalid()
        {
            //Arrange
            string setPassUri = "/api/Users/password/set";
            var password = new SetPasswordDto
            {
                Login = DbSeed.ChallangePassword.NotExpired.Login,
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                NewPassword = "aaaAA11!",
                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword.ToUpper()
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(setPassUri, password);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
            var responseProblem = await response.GetProblemDetailsAsync();

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("User email, login or temporaty password is invalid");
        }

        [Fact]
        public async Task ResetPassword_ReturnNotFound_WhenUserNotExist()
        {
            //Arrange
            string resetPasswordUri = "/api/Users/password/reset";
            var resetPasswordRequest = new PasswordBase
            {
                Email = "SBEve@ww.aa",
                Login = "AbbAAA11",
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(
                    resetPasswordUri,
                    resetPasswordRequest);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        }

        [Fact]
        public async Task ResetPassword_ReturnUnauthorized_WhenUserIsSuspended()
        {
            //Arrange
            string resetPasswordUri = "/api/Users/password/reset";
            var resetPasswordRequest = new PasswordBase
            {
                Email = DbSeed.User.User4.Email,
                Login = DbSeed.User.User4.Login,
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(
                    resetPasswordUri,
                    resetPasswordRequest);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task ResetPassword_ReturnUnauthorized_WhenUserLoginNotMatch()
        {
            //Arrange
            string resetPasswordUri = "/api/Users/password/reset";
            var resetPasswordRequest = new PasswordBase
            {
                Email = DbSeed.User.User5.Email,
                Login = DbSeed.User.User5.Login.ToUpper()
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(
                    resetPasswordUri,
                    resetPasswordRequest);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task ResetPassword_ReturnNoContent_WhenChallangeNotExpired()
        {
            //Arrange
            string resetPasswordUri = "/api/Users/password/reset";
            var resetPasswordRequest = new PasswordBase
            {
                Email = DbSeed.User.User3.Email,
                Login = DbSeed.User.User3.Login
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(
                    resetPasswordUri,
                    resetPasswordRequest);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ResetPassword_ReturnBadRequest_WhenChallangeNotExpired()
        {
            //Arrange
            string resetPasswordUri = "/api/Users/password/reset";
            var resetPasswordRequest = new PasswordBase
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(
                    resetPasswordUri,
                    resetPasswordRequest);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task ChangePassword_ReturnBadRequest_WhenPasswordsAreEqual()
        {
            //Arrange
            string changePassUri = "/api/Users/password/change";
            var changePassword = new ChangeUserPasswordDto
            {
                Password = "AAAaaa11!1",
                NewPassword = "AAAaaa11!1"
            };

            //Act
            var changePassResponse = await _client
                .PostAsJsonAsync(
                    changePassUri,
                    changePassword);

            //Assert
            changePassResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await changePassResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Contain("Current password and new password can't be equal");
        }

        [Fact]
        public async Task ChangePassword_ReturnUnauthorized_WhenPasswordIsInvalid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string changePassUri = "/api/Users/password/change";
            var changePassword = new ChangeUserPasswordDto
            {
                Password = "AAAAAAAAAAAAAA",
                NewPassword = "AAaaa1!1"
            };
            var login = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User11.Email,
                Password = DbSeed.User.User11.Password
            };

            //Act
            _client.DefaultRequestHeaders.Authorization = null;

            var loginResponse = await _client
                .PostAsJsonAsync(
                    loginUri,
                    login);
            var jwt = await loginResponse.GetTokenAsync();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                jwt!.AccessToken);

            var changePassResponse = await _client
                .PostAsJsonAsync(
                    changePassUri,
                    changePassword);

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            changePassResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await changePassResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Contain("Email or password is invalid");
        }

        [Fact]
        public async Task ChangePassword_ReturnForbiden_WhenChangeIsSuspended()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string changePassUri = "/api/Users/password/change";
            var changePassword = new ChangeUserPasswordDto
            {
                Password = "AAAAAAAAAAAAAA",
                NewPassword = "AAaaa1!1"
            };
            var login = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User10.Email,
                Password = DbSeed.User.User10.Password
            };

            //Act
            _client.DefaultRequestHeaders.Authorization = null;

            var loginResponse = await _client
                .PostAsJsonAsync(
                    loginUri,
                    login);
            var jwt = await loginResponse.GetTokenAsync();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                jwt!.AccessToken);

            for (int i = 0; i < 4; i++)
            {
                await _client.PostAsJsonAsync(
                    changePassUri,
                    changePassword);
            }
            var changePassResponse = await _client
                .PostAsJsonAsync(
                    changePassUri,
                    changePassword);

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            changePassResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            var responseProblem = await changePassResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Forbidden");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            responseProblem?.Message.Should().Contain("Password change has been suspended");
        }

        [Fact]
        public async Task ChangePassword_ReturnNoContent()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string changePassUri = "/api/Users/password/change";
            var changePassword = new ChangeUserPasswordDto
            {
                Password = DbSeed.User.User11.Password,
                NewPassword = "AAaaa1!1"
            };
            var login = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User11.Email,
                Password = DbSeed.User.User11.Password
            };

            //Act
            _client.DefaultRequestHeaders.Authorization = null;

            var loginResponse = await _client
                .PostAsJsonAsync(
                    loginUri,
                    login);
            var jwt = await loginResponse.GetTokenAsync();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                jwt!.AccessToken);

            var changePassResponse = await _client
                .PostAsJsonAsync(
                    changePassUri,
                    changePassword);

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            changePassResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
