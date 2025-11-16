using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace BudgetTracker.Tests.FunctionalTests.User
{
    public class PostUserTests : IntegrationTestBase
    {
        public PostUserTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task ShouldReturnConflict_OnRegisterInitialize_WhenEmailAlreadyExist()
        {
            //Arrange
            string uri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = DbSeed.User.User7.Email,
                Login = "Someone12",
                Password = "aaaAAA11!"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(uri, registerForm);

            var responseProblem = await response
                .GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Conflict");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status409Conflict);
            responseProblem?.Message.Should().Be("Adres email or login already registered");
        }

        [Fact]
        public async Task ShouldReturnConflict_OnRegisterInitialize_WhenLoginAlreadyExist()
        {
            //Arrange
            string uri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "Someone@example.com",
                Login = DbSeed.User.User7.Login,
                Password = "aaaAAA11!"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(uri, registerForm);

            var responseProblem = await response
                .GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Conflict");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status409Conflict);
            responseProblem?.Message.Should().Be("Adres email or login already registered");
        }

        [Fact]
        public async Task ShouldReturnNoContent_OnRegisterConfirm()
        {
            //Arrange
            string registerUri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "Someone@example.com",
                Login = "Someone33",
                Password = "aaaAAA11!"
            };

            string registerConfirmUri = "/api/Users/register/complete";
            var registerCompleteForm = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = DbSeed.MockCode
            };

            //Act
            var reisterInitResponse = await _client
                .PostAsJsonAsync(registerUri, registerForm);

            var registerConfirmResponse = await _client
                .PostAsJsonAsync(registerConfirmUri, registerCompleteForm);

            //Assert
            reisterInitResponse.Should().NotBeNull();
            reisterInitResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            registerConfirmResponse.Should().NotBeNull();
            registerConfirmResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ShouldReturnNotFound_OnRegisterComplete_WhenUserIsNotRegistered()
        {
            //Arrange
            string registerConfirmUri = "/api/Users/register/complete";
            var registerCompleteForm = new ChallangeEmailDto
            {
                Email = "Someone@some.com",
                Code = DbSeed.MockCode
            };

            //Act
            var registerConfirmResponse = await _client
                .PostAsJsonAsync(registerConfirmUri, registerCompleteForm);

            var responseProblem = await registerConfirmResponse
                .GetProblemDetailsAsync();

            //Assert
            registerConfirmResponse.Should().NotBeNull();
            registerConfirmResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("User is not registered");
        }

        [Fact]
        public async Task ShouldReturnNotFound_OnRegisterComplete_WhenUserIsRegistered()
        {
            //Arrange
            string registerUri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "Someone@example.com",
                Login = "Someone33",
                Password = "aaaAAA11!"
            };

            string registerConfirmUri = "/api/Users/register/complete";
            var registerCompleteForm = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = DbSeed.MockCode
            };

            //Act
            var reisterInitResponse = await _client
                .PostAsJsonAsync(registerUri, registerForm);

            var registerConfirmResponse = await _client
                .PostAsJsonAsync(registerConfirmUri, registerCompleteForm);

            var secondRegisterConfirmResponse = await _client
                .PostAsJsonAsync(registerConfirmUri, registerCompleteForm);

            var responseProblem = await secondRegisterConfirmResponse
                .GetProblemDetailsAsync();

            //Assert
            reisterInitResponse.Should().NotBeNull();
            reisterInitResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            registerConfirmResponse.Should().NotBeNull();
            registerConfirmResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            secondRegisterConfirmResponse.Should().NotBeNull();
            secondRegisterConfirmResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("No pending email confirmation");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnRegisterComplete_WhenCodeIsInvalid()
        {
            //Arrange
            string registerUri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "Someone@example.com",
                Login = "Someone33",
                Password = "aaaAAA11!"
            };

            string registerConfirmUri = "/api/Users/register/complete";
            var registerCompleteForm = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = "000111000"
            };

            //Act
            var reisterInitResponse = await _client
                .PostAsJsonAsync(registerUri, registerForm);

            var registerConfirmResponse = await _client
                .PostAsJsonAsync(registerConfirmUri, registerCompleteForm);

            var responseProblem = await registerConfirmResponse.GetProblemDetailsAsync();

            //Assert
            reisterInitResponse.Should().NotBeNull();
            reisterInitResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            registerConfirmResponse.Should().NotBeNull();
            registerConfirmResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Code is invalid - email was not confirmed");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnRegisterComplete_WhenOperationIsInvalid()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Email,
                Password = DbSeed.User.User1.Password
            };

            string changeEmailUrl = "/api/Users/email/change/initialize";
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "SuperMail@example.com",
                Password = DbSeed.User.User1.Password
            };

            string registerConfirmUrl = "/api/Users/register/complete";
            var registerConfirmForm = new ChallangeEmailDto
            {
                Email = DbSeed.User.User1.Email,
                Code = DbSeed.MockCode
            };

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var changeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmailUrl);
            var serialisedJson = JsonConvert.SerializeObject(changeEmailForm);
            changeEmailRequest.Content = new StringContent(serialisedJson!, Encoding.UTF8, "application/json");
            changeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var changeEmailResponse = await _client.SendAsync(changeEmailRequest);

            var registerConfirm = await _client
                .PostAsJsonAsync(registerConfirmUrl, registerConfirmForm);

            var responseProblem = await registerConfirm.GetProblemDetailsAsync();

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            changeEmailResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            registerConfirm.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid operation, use other endpoint");
        }

        [Fact]
        public async Task ShouldReturnUnprocessableEntity_OnRegisterInitialize_WhenEmailIsInvalid()
        {
            //Arrange
            string registerUrl = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "aaaa",
                Login = "AAAbc",
                Password = "aaaAAA11!"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(registerUrl, registerForm);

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
        public async Task ShouldReturnUnprocessableEntity_OnRegisterInitialize_WhenPasswordIsTooWeak()
        {
            //Arrange
            string registerUrl = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "aaaa@aa.aa",
                Login = "AAaaaa123",
                Password = "thisisdummypassword"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(registerUrl, registerForm);

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task ShouldReturnGone_OnRegisterConfirm()
        {
            //Arrange
            string confirmUri = "/api/Users/register/complete";
            var registerConfirmForm = new ChallangeEmailDto
            {
                Email = DbSeed.ChallangeEmail.Expired.Email,
                Code = DbSeed.ChallangeEmail.Expired.ChallangeCode
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(confirmUri, registerConfirmForm);

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Gone);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Gone");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status410Gone);
            responseProblem?.Message.Should().Be("Confirmation code has expired");
        }

        [Fact]
        public async Task ShouldReturnNoContent_OnRegisterComplete_WhenChallangeWasRefreshed()
        {
            //Arrange
            string confirmUri = "/api/Users/register/complete";
            var registerConfirmForm = new ChallangeEmailDto
            {
                Email = DbSeed.ChallangeEmail.Expired.Email,
                Code = DbSeed.ChallangeEmail.Expired.ChallangeCode
            };

            //Act
            var firstRegisterCondirm = await _client
                .PostAsJsonAsync(confirmUri, registerConfirmForm);

            var responseProblem = await firstRegisterCondirm
                .GetProblemDetailsAsync();

            registerConfirmForm.Code = DbSeed.MockCode;

            var secondRegisterCondirm = await _client
                .PostAsJsonAsync(confirmUri, registerConfirmForm);

            //Assert
            firstRegisterCondirm.Should().NotBeNull();
            firstRegisterCondirm.StatusCode.Should().Be(HttpStatusCode.Gone);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Gone");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status410Gone);
            responseProblem?.Message.Should().Be("Confirmation code has expired");

            secondRegisterCondirm.Should().NotBeNull();
            secondRegisterCondirm.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ShouldReturnNotFound_OnEmailResend_WhenUserNotExist()
        {
            //Arrange
            string resendUri = "/api/Users/email/resend?email=duperLongAndExtraPassword@a.aa";

            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("Email not found");
        }

        [Fact]
        public async Task ShouldReturnNotFound_OnEmailResend_WhenChallangeNotExist()
        {
            //Arrange
            string resendUri = $"/api/Users/email/resend?email={DbSeed.User.User10.Email}";

            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("No pending email confirmation");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnEmailResend_WhenLockIsActive()
        {
            //Arrange
            string registerUri = "/api/Users/register/initialize";
            var registrationForm = new RegisterUserDto
            {
                Email = "testEmail@aa.aaa",
                Login = "teEmail",
                Password = "aaaAAA11!"
            };

            string resendUri = $"/api/Users/email/resend?email={registrationForm.Email}";

            //Act
            var registerResponse = await _client
                .PostAsJsonAsync(registerUri, registrationForm);

            var resendReposne = await _client
                .PostAsJsonAsync(resendUri, "");

            var responseProblem = await resendReposne.GetProblemDetailsAsync();

            //Assert
            resendReposne.Should().NotBeNull();
            registerResponse.Should().NotBeNull();
            resendReposne.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            registerResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Contain("Unable to resend code, wait untill");
        }

        [Fact]
        public async Task ShouldReturnNoContent_OnEmailResend_WhenChallangeCodeIsExpired()
        {
            //Arrange
            string resendUri = $"/api/Users/email/resend?email={DbSeed.ChallangeEmail.Expired.Email}";

            //Act
            var response = await _client.PostAsJsonAsync(resendUri, "");

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task ShouldReturnUnauthorized_OnInitializeEmailChange()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User3.Email,
                Password = DbSeed.User.User3.Password
            };

            string changeEmailUrl = "/api/Users/email/change/initialize";
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "myNewEmail@op.pl",
                Password = "superDummyPass"
            };

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var changeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmailUrl);
            var serialisedJson = JsonConvert.SerializeObject(changeEmailForm);
            changeEmailRequest.Content = new StringContent(serialisedJson!, Encoding.UTF8, "application/json");
            changeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var changeEmailResponse = await _client.SendAsync(changeEmailRequest);

            var responseProblem = await changeEmailResponse.GetProblemDetailsAsync();

            //Assert
            loginResponse.Should().NotBeNull();
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            changeEmailResponse.Should().NotBeNull();
            changeEmailResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnEmailChangeInitialize_WhenUserHasPendingEmailChange()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User3.Email,
                Password = DbSeed.User.User3.Password
            };

            string changeEmailUrl = "/api/Users/email/change/initialize";
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "myNewEmail@op.pl",
                Password = DbSeed.User.User3.Password
            };

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var serialisedJson = JsonConvert.SerializeObject(changeEmailForm);

            var firstConfirmChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmailUrl);
            firstConfirmChangeEmailRequest.Content = new StringContent(serialisedJson!, Encoding.UTF8, "application/json");
            firstConfirmChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");

            var secondConfirmChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmailUrl);
            secondConfirmChangeEmailRequest.Content = new StringContent(serialisedJson!, Encoding.UTF8, "application/json");
            secondConfirmChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");

            var firstConfirmChangeEmailResponse = await _client.SendAsync(firstConfirmChangeEmailRequest);

            var secondConfirmChangeEmailResponse = await _client.SendAsync(secondConfirmChangeEmailRequest);

            var responseProblem = await secondConfirmChangeEmailResponse.GetProblemDetailsAsync();

            //Assert
            loginResponse.Should().NotBeNull();
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            firstConfirmChangeEmailResponse.Should().NotBeNull();
            firstConfirmChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            secondConfirmChangeEmailResponse.Should().NotBeNull();
            secondConfirmChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("You have already requested for email change");
        }

        [Fact]
        public async Task ShouldReturnNotFound_OnEmailChangeComplete_WhenNoPendingEmailConfirmation()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User3.Email,
                Password = DbSeed.User.User3.Password
            };

            string changeEmaiCompletelUrl = "/api/Users/email/change/complete?code=000111000";

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var confirmChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmaiCompletelUrl);
            confirmChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var confirmChangeEmailResponse = await _client.SendAsync(confirmChangeEmailRequest);

            var responseProblem = await confirmChangeEmailResponse.GetProblemDetailsAsync();

            //Assert
            loginResponse.Should().NotBeNull();
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            confirmChangeEmailResponse.Should().NotBeNull();
            confirmChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("No pending email confirmation");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnEmailChangeComplete_WhenCodeIsInvalid()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User3.Email,
                Password = DbSeed.User.User3.Password
            };

            string changeEmailInitializeUrl = "api/Users/email/change/initialize";
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "someone@ap.ww",
                Password = DbSeed.User.User3.Password
            };

            string changeEmaiCompletelUrl = "/api/Users/email/change/complete?code=000111000";

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var jsonContent = JsonConvert.SerializeObject(changeEmailForm);
            var initializeChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmailInitializeUrl);
            initializeChangeEmailRequest.Content = new StringContent(jsonContent!, Encoding.UTF8, "application/json");
            initializeChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var initializeChangeEmailResponse = await _client.SendAsync(initializeChangeEmailRequest);

            var confirmChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmaiCompletelUrl);
            confirmChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var confirmChangeEmailResponse = await _client.SendAsync(confirmChangeEmailRequest);

            var responseProblem = await confirmChangeEmailResponse.GetProblemDetailsAsync();

            //Assert
            loginResponse.Should().NotBeNull();
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            initializeChangeEmailResponse.Should().NotBeNull();
            initializeChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            confirmChangeEmailResponse.Should().NotBeNull();
            confirmChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Code is invalid - email was not confirmed");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnEmailChangeComplete_WhenUserIsSuspended()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User3.Email,
                Password = DbSeed.User.User3.Password
            };

            string changeEmailInitializeUrl = "api/Users/email/change/initialize";
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "someone@ap.ww",
                Password = DbSeed.User.User3.Password
            };

            string changeEmaiCompletelUrl = "/api/Users/email/change/complete?code=000111000";

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var jsonContent = JsonConvert.SerializeObject(changeEmailForm);
            var initializeChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmailInitializeUrl);
            initializeChangeEmailRequest.Content = new StringContent(jsonContent!, Encoding.UTF8, "application/json");
            initializeChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var initializeChangeEmailResponse = await _client.SendAsync(initializeChangeEmailRequest);

            for (int i = 0; i < 4; i++)
            {
                var request = new HttpRequestMessage(HttpMethod.Post, changeEmaiCompletelUrl);
                request.Headers.Add(
                    "Cookie",
                    $"AccessToken={token!.AccessToken}");
                await _client.SendAsync(request);

            }
            var confirmChangeEmailRequest = new HttpRequestMessage(HttpMethod.Post, changeEmaiCompletelUrl);
            confirmChangeEmailRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            var confirmChangeEmailResponse = await _client.SendAsync(confirmChangeEmailRequest);

            var responseProblem = await confirmChangeEmailResponse.GetProblemDetailsAsync();

            //Assert
            loginResponse.Should().NotBeNull();
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            initializeChangeEmailResponse.Should().NotBeNull();
            initializeChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            confirmChangeEmailResponse.Should().NotBeNull();
            confirmChangeEmailResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Contain("You have provided multiple times wrong password or code. You has been suspended to");
        }

        [Fact]
        public async Task ShouldReturnUnauthorized_OnInitializeResetPassword_WhenUserNotExist()
        {
            //Arrange
            string url = "/api/Users/password/reset/initialize";
            var changePassForm = new ResetPasswordDto
            {
                Email = "aaab@aa.aa",
                Login = "aaab",
                NewPassword = "aaaAA11!"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(url, changePassForm);

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        }

        [Fact]
        public async Task ShouldReturnUnauthorized_OnInitializeResetPassword_WhenLoginNotMatchToEmail()
        {
            //Arrange
            string url = "/api/Users/password/reset/initialize";
            var changePassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User7.Email,
                Login = "aaab",
                NewPassword = "aaaAA11!"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(url, changePassForm);

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        }

        [Fact]
        public async Task ShouldReturnForbiden_OnInitializeResetPassword_WhenUserIsSuspended()
        {
            //Arrange
            string url = "/api/Users/password/reset/initialize";
            var changePassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User4.Email,
                Login = DbSeed.User.User4.Login,
                NewPassword = "aaaAA11!"
            };

            //Act
            var response = await _client
                .PostAsJsonAsync(url, changePassForm);

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Forbidden");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            responseProblem?.Message.Should().Contain("Your account is suspended");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnInitializeResetPassword_WhenIsActivePasswordChange()
        {
            //Arrange
            string url = "/api/Users/password/reset/initialize";
            var changePassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login,
                NewPassword = "aaaAA11!"
            };

            //Act
            var firstResponse = await _client
                .PostAsJsonAsync(url, changePassForm);

            var secondResponse = await _client
                .PostAsJsonAsync(url, changePassForm);

            var responseProblem = await secondResponse.GetProblemDetailsAsync();

            //Assert
            firstResponse.Should().NotBeNull();
            firstResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            secondResponse.Should().NotBeNull();
            secondResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("You have already requested for password change");
        }

        [Fact]
        public async Task ShouldReturnOk_WhenPasswordHasChanged()
        {
            //Arrange
            string initResetPassUrl = "/api/Users/password/reset/initialize";
            var resetPassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User8.Email,
                Login = DbSeed.User.User8.Login,
                NewPassword = "aaaAA11!"
            };

            string confirmResetPassUrl = $"/api/Users/password/reset/complete?" +
                $"email={resetPassForm.Email}&challengePassword={DbSeed.MockPassword}";

            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = resetPassForm.Email,
                Password = resetPassForm.NewPassword
            };

            //Act
            var initPassResetResponse = await _client
                .PostAsJsonAsync(initResetPassUrl, resetPassForm);

            var confirmPassResetResponse = await _client
                .PostAsJsonAsync(confirmResetPassUrl, "");

            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            //Assert
            initPassResetResponse.Should().NotBeNull();
            initPassResetResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            confirmPassResetResponse.Should().NotBeNull();
            confirmPassResetResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            loginResponse.Should().NotBeNull();
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ShouldReturnNotFound_OnResetPassComplete_WhenChallangeNotExist()
        {
            //Arrange
            string url = $"/api/Users/password/reset/complete?" +
                $"email=aaa@aa.aa&challengePassword={DbSeed.MockPassword}";

            //Act
            var response = await _client
                .PostAsJsonAsync(url, "");

            var responseProblem = await response.GetProblemDetailsAsync();

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().Be("No pending password request");
        }

        [Fact]
        public async Task ShouldReturnUnauthorized_OnResetPassComplete_WhenUserNotExist()
        {
            //Arrange
            string initResetPassUrl = "/api/Users/password/reset/initialize";
            var resetPassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User13.Email,
                Login = DbSeed.User.User13.Login,
                NewPassword = "aaaAA11!"
            };

            string confirmResetPassUrl = $"/api/Users/password/reset/complete?" +
                $"email={resetPassForm.Email}&challengePassword=1234567891234";

            //Act
            var initResetPassResponse = await _client
                .PostAsJsonAsync(initResetPassUrl, resetPassForm);

            for (int i = 0; i < 4; i++)
            {
                await _client.PostAsJsonAsync(confirmResetPassUrl, "");
            }

            var completeResetPassResponse = await _client
                .PostAsJsonAsync(confirmResetPassUrl, "");

            var responseProblem = await completeResetPassResponse.GetProblemDetailsAsync();

            //Assert
            completeResetPassResponse.Should().NotBeNull();
            completeResetPassResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Forbidden");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            responseProblem?.Message.Should().Contain("You have provided multiple times wrong password or code. You has been suspended to");
        }

        [Fact]
        public async Task ShouldReturnBadRequest_OnResetPassComplete_WhenCodeIsInvalid()
        {
            //Arrange
            string initResetPassUrl = "/api/Users/password/reset/initialize";
            var resetPassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User13.Email,
                Login = DbSeed.User.User13.Login,
                NewPassword = "aaaAA11!"
            };

            string confirmResetPassUrl = $"/api/Users/password/reset/complete?" +
                $"email={resetPassForm.Email}&challengePassword=1234567891234";

            //Act
            var initResetPassResponse = await _client
                .PostAsJsonAsync(initResetPassUrl, resetPassForm);

            var completeResetPassResponse = await _client
                .PostAsJsonAsync(confirmResetPassUrl, "");

            var responseProblem = await completeResetPassResponse.GetProblemDetailsAsync();

            //Assert
            completeResetPassResponse.Should().NotBeNull();
            completeResetPassResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Password is invalid - password was not changed");
        }

        [Fact]
        public async Task ShouldReturnForbiden_OnResetPassComplete_WhenCodeIsInvalid()
        {
            //Arrange
            string initResetPassUrl = "/api/Users/password/reset/initialize";
            var resetPassForm = new ResetPasswordDto
            {
                Email = DbSeed.User.User13.Email,
                Login = DbSeed.User.User13.Login,
                NewPassword = "aaaAA11!"
            };

            string confirmResetPassUrl = $"/api/Users/password/reset/complete?" +
                $"email={resetPassForm.Email}&challengePassword=1234567891234";

            //Act
            var initResetPassResponse = await _client
                .PostAsJsonAsync(initResetPassUrl, resetPassForm);

            for (int i = 0; i < 4; i++)
            {
                await _client.PostAsJsonAsync(confirmResetPassUrl, "");
            }

            var completeResetPassResponse = await _client
                .PostAsJsonAsync(confirmResetPassUrl, "");

            var responseProblem = await completeResetPassResponse.GetProblemDetailsAsync();

            //Assert
            completeResetPassResponse.Should().NotBeNull();
            completeResetPassResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);

            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Forbidden");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
            responseProblem?.Message.Should().Contain("You have provided multiple times wrong password or code. You has been suspended to");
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
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User11.Email,
                Password = DbSeed.User.User11.Password
            };

            string changePassUrl = "/api/Users/password/change";
            var changePassForm = new ChangeUserPasswordDto
            {
                Password = "AAAAAAAAAAAAAA",
                NewPassword = "AAaaa1!1"
            };

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var jsonContent = JsonConvert.SerializeObject(changePassForm);
            var changePassRequest = new HttpRequestMessage(HttpMethod.Post, changePassUrl);
            changePassRequest.Content = new StringContent(jsonContent!, Encoding.UTF8, "application/json");
            changePassRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");
            _client.DefaultRequestHeaders.Authorization = null;

            var changePassResponse = await _client
                .SendAsync(changePassRequest);

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            changePassResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var responseProblem = await changePassResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unauthorized");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
            responseProblem?.Message.Should().Contain("Email not confirmed or login, email, password is invalid");
        }

        [Fact]
        public async Task ChangePassword_ReturnForbiden_WhenChangeIsSuspended()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User10.Email,
                Password = DbSeed.User.User10.Password
            };

            string changePassUrl = "/api/Users/password/change";
            var changePasswordForm = new ChangeUserPasswordDto
            {
                Password = "AAAAAAAAAAAAAA",
                NewPassword = "AAaaa1!1"
            };

            //Act
            var loginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await loginResponse.GetTokenAsync();
            var jsonContent = JsonConvert.SerializeObject(changePasswordForm);
            for (int i = 0; i < 4; i++)
            {
                var changeRequest = new HttpRequestMessage(HttpMethod.Post, changePassUrl);
                changeRequest.Content = new StringContent(jsonContent!, Encoding.UTF8, "application/json");
                changeRequest.Headers.Add(
                    "Cookie",
                    $"AccessToken={token!.AccessToken}");

                await _client
                    .SendAsync(changeRequest);
            }

            var changePasswordRequest = new HttpRequestMessage(HttpMethod.Post, changePassUrl);
            changePasswordRequest.Content = new StringContent(jsonContent!, Encoding.UTF8, "application/json");
            changePasswordRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");

            var changePassResponse = await _client
                .SendAsync(changePasswordRequest);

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
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User11.Email,
                Password = DbSeed.User.User11.Password
            };

            string changePassUrl = "/api/Users/password/change";
            var changePasswordForm = new ChangeUserPasswordDto
            {
                Password = DbSeed.User.User11.Password,
                NewPassword = "AAaaa1!1"
            };

            //Act
            var firstLoginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            var token = await firstLoginResponse.GetTokenAsync();
            var jsonContent = JsonConvert.SerializeObject(changePasswordForm);

            var changePasswordRequest = new HttpRequestMessage(HttpMethod.Post, changePassUrl);
            changePasswordRequest.Content = new StringContent(jsonContent!, Encoding.UTF8, "application/json");
            changePasswordRequest.Headers.Add(
                "Cookie",
                $"AccessToken={token!.AccessToken}");

            var changePassResponse = await _client
                .SendAsync(changePasswordRequest);

            loginForm.Password = changePasswordForm.NewPassword;
            var secondLoginResponse = await _client
                .PostAsJsonAsync(loginUrl, loginForm);

            //Assert
            firstLoginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            changePassResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            secondLoginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
