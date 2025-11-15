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

            string registerConfirmUri = "/api/Users/register/confirm";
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
        public async Task ShouldReturnNotFound_OnRegisterConfirm_WhenUserIsNotRegistered()
        {
            //Arrange
            string registerConfirmUri = "/api/Users/register/confirm";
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
        public async Task ShouldReturnNotFound_OnRegisterConfirm_WhenUserIsRegistered()
        {
            //Arrange
            string registerUri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "Someone@example.com",
                Login = "Someone33",
                Password = "aaaAAA11!"
            };

            string registerConfirmUri = "/api/Users/register/confirm";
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
        public async Task ShouldReturnBadRequest_OnRegisterConfirm_WhenCodeIsInvalid()
        {
            //Arrange
            string registerUri = "/api/Users/register/initialize";
            var registerForm = new RegisterUserDto
            {
                Email = "Someone@example.com",
                Login = "Someone33",
                Password = "aaaAAA11!"
            };

            string registerConfirmUri = "/api/Users/register/confirm";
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
        public async Task ShouldReturnBadRequest_OnRegisterConfirm_WhenOperationIsInvalid()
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

            string registerConfirmUrl = "/api/Users/register/confirm";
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
            string confirmUri = "/api/Users/register/confirm";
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
        public async Task ShouldReturnNoContent_OnRegisterConfirm_WhenChallangeWasRefreshed()
        {
            //Arrange
            string confirmUri = "/api/Users/register/confirm";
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
            responseProblem?.Message.Should().Be("Unable to resend code, wait untill");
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
        public async Task ShouldReturnNotFound_OnEmailChangeConfirm_WhenNoPendingEmailConfirmation()
        {
            //Arrange
            string loginUrl = "/api/Auth/login";
            var loginForm = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User3.Email,
                Password = DbSeed.User.User3.Password
            };

            string changeEmaiCompletelUrl = "/api/Users/email/change/confirm?code=000111000";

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
        public async Task ShouldReturnBadRequest_OnEmailChangeConfirm_WhenCodeIsInvalid()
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

            string changeEmaiCompletelUrl = "/api/Users/email/change/confirm?code=000111000";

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
        public async Task ShouldReturnBadRequest_OnEmailChangeConfirm_WhenUserIsSuspended()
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

            string changeEmaiCompletelUrl = "/api/Users/email/change/confirm?code=000111000";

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

        //implement change password tests

        //[Fact]
        //public async Task Should_ReturnOk_WhenUserResetsAndSetNewPassword()
        //{
        //    //Arrange
        //    string setPassUri = "/api/Users/password/set";
        //    string loginUri = "/api/Auth/login";
        //    var password = new NewPasswordDto
        //    {
        //        Login = DbSeed.ChallangePassword.NotExpired.Login,
        //        Email = DbSeed.ChallangePassword.NotExpired.Email,
        //        NewPassword = "aaaAA1@!1",
        //        ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
        //    };
        //    var loginCreditionals = new LoginDto
        //    {
        //        EmailOrLogin = password.Login,
        //        Password = password.NewPassword
        //    };

        //    //Act
        //    var setPassResponse = await _client
        //        .PostAsJsonAsync(setPassUri, password);
        //    var loginResponse = await _client
        //        .PostAsJsonAsync(loginUri, loginCreditionals);

        //    //Assert
        //    setPassResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        //    loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        //}

        //[Fact]
        //public async Task Should_ReturnGone_WhenChallangeExpired()
        //{
        //    //Arrange
        //    string setPassUri = "/api/Users/password/set";
        //    var password = new NewPasswordDto
        //    {
        //        Login = DbSeed.ChallangePassword.Expired.Login,
        //        Email = DbSeed.ChallangePassword.Expired.Email,
        //        NewPassword = "aaaAA1@!1",
        //        ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(setPassUri, password);

        //    //Assert
        //    response.StatusCode.Should().Be(HttpStatusCode.Gone);
        //    var responseProblem = await response.GetProblemDetailsAsync();

        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Gone");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status410Gone);
        //    responseProblem?.Message.Should().Be("Temporary password has expired");
        //}

        //[Fact]
        //public async Task Should_ReturnNotFound_WhenChallangeNotFound()
        //{
        //    //Arrange
        //    string setPassUri = "/api/Users/password/set";
        //    var password = new NewPasswordDto
        //    {
        //        Login = "abby1",
        //        Email = "grabby@aa.aa",
        //        NewPassword = "aaaAA1@!1",
        //        ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(setPassUri, password);

        //    //Assert
        //    response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        //    var responseProblem = await response.GetProblemDetailsAsync();

        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Not Found");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        //    responseProblem?.Message.Should().Be("No pending password request");
        //}

        //[Fact]
        //public async Task Should_ReturnUnauthorized_WhenChallangePasswordIsInvalid()
        //{
        //    //Arrange
        //    string setPassUri = "/api/Users/password/set";
        //    var password = new NewPasswordDto
        //    {
        //        Login = DbSeed.ChallangePassword.NotExpired.Login,
        //        Email = DbSeed.ChallangePassword.NotExpired.Email,
        //        NewPassword = "aaaAA11!",
        //        ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword.ToUpper()
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(setPassUri, password);

        //    //Assert
        //    response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        //    var responseProblem = await response.GetProblemDetailsAsync();

        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Unauthorized");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        //    responseProblem?.Message.Should().Be("Temporary password is invalid");
        //}

        //[Fact]
        //public async Task ResetPassword_ReturnUnauthorized_WhenUserNotExist()
        //{
        //    //Arrange
        //    string resetPasswordUri = "/api/Users/password/reset";
        //    var resetPasswordRequest = new PasswordBase
        //    {
        //        Email = "SBEve@ww.aa",
        //        Login = "AbbAAA11",
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(
        //            resetPasswordUri,
        //            resetPasswordRequest);

        //    //Assert
        //    response.Should().NotBeNull();
        //    response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        //    var responseProblem = await response.GetProblemDetailsAsync();
        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Unauthorized");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        //    responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        //}

        //[Fact]
        //public async Task ResetPassword_ReturnUnauthorized_WhenUserIsSuspended()
        //{
        //    //Arrange
        //    string resetPasswordUri = "/api/Users/password/reset";
        //    var resetPasswordRequest = new PasswordBase
        //    {
        //        Email = DbSeed.User.User4.Email,
        //        Login = DbSeed.User.User4.Login,
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(
        //            resetPasswordUri,
        //            resetPasswordRequest);

        //    //Assert
        //    response.Should().NotBeNull();
        //    response.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        //    var responseProblem = await response.GetProblemDetailsAsync();
        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Forbidden");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        //    responseProblem?.Message.Should().Contain("Your account is suspended");
        //}

        //[Fact]
        //public async Task ResetPassword_ReturnUnauthorized_WhenUserLoginNotMatch()
        //{
        //    //Arrange
        //    string resetPasswordUri = "/api/Users/password/reset";
        //    var resetPasswordRequest = new PasswordBase
        //    {
        //        Email = DbSeed.User.User5.Email,
        //        Login = DbSeed.User.User5.Login.ToUpper()
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(
        //            resetPasswordUri,
        //            resetPasswordRequest);

        //    //Assert
        //    response.Should().NotBeNull();
        //    response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        //    var responseProblem = await response.GetProblemDetailsAsync();
        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Unauthorized");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        //    responseProblem?.Message.Should().Be("Email not confirmed or login, email, password is invalid");
        //}

        //[Fact]
        //public async Task ResetPassword_ReturnNoContent_WhenChallangeNotExpired()
        //{
        //    //Arrange
        //    string resetPasswordUri = "/api/Users/password/reset";
        //    var resetPasswordRequest = new PasswordBase
        //    {
        //        Email = DbSeed.User.User3.Email,
        //        Login = DbSeed.User.User3.Login
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(
        //            resetPasswordUri,
        //            resetPasswordRequest);

        //    //Assert
        //    response.Should().NotBeNull();
        //    response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        //}

        //[Fact]
        //public async Task ResetPassword_ReturnBadRequest_WhenChallangeNotExpired()
        //{
        //    //Arrange
        //    string resetPasswordUri = "/api/Users/password/reset";
        //    var resetPasswordRequest = new PasswordBase
        //    {
        //        Email = DbSeed.ChallangePassword.NotExpired.Email,
        //        Login = DbSeed.ChallangePassword.NotExpired.Login
        //    };

        //    //Act
        //    var response = await _client
        //        .PostAsJsonAsync(
        //            resetPasswordUri,
        //            resetPasswordRequest);

        //    //Assert
        //    response.Should().NotBeNull();
        //    response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        //}

        //[Fact]
        //public async Task ChangePassword_ReturnBadRequest_WhenPasswordsAreEqual()
        //{
        //    //Arrange
        //    string changePassUri = "/api/Users/password/change";
        //    var changePassword = new ChangeUserPasswordDto
        //    {
        //        Password = "AAAaaa11!1",
        //        NewPassword = "AAAaaa11!1"
        //    };

        //    //Act
        //    var changePassResponse = await _client
        //        .PostAsJsonAsync(
        //            changePassUri,
        //            changePassword);

        //    //Assert
        //    changePassResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        //    var responseProblem = await changePassResponse.GetProblemDetailsAsync();
        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Bad Request");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        //    responseProblem?.Message.Should().Contain("Current password and new password can't be equal");
        //}

        //[Fact]
        //public async Task ChangePassword_ReturnUnauthorized_WhenPasswordIsInvalid()
        //{
        //    //Arrange
        //    string loginUri = "/api/Auth/login";
        //    string changePassUri = "/api/Users/password/change";
        //    var changePassword = new ChangeUserPasswordDto
        //    {
        //        Password = "AAAAAAAAAAAAAA",
        //        NewPassword = "AAaaa1!1"
        //    };
        //    var login = new LoginDto
        //    {
        //        EmailOrLogin = DbSeed.User.User11.Email,
        //        Password = DbSeed.User.User11.Password
        //    };

        //    //Act
        //    _client.DefaultRequestHeaders.Authorization = null;

        //    var loginResponse = await _client
        //        .PostAsJsonAsync(
        //            loginUri,
        //            login);
        //    var jwt = await loginResponse.GetTokenAsync();

        //    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        //        "Bearer",
        //        jwt!.AccessToken);

        //    var changePassResponse = await _client
        //        .PostAsJsonAsync(
        //            changePassUri,
        //            changePassword);

        //    _client.DefaultRequestHeaders.Authorization = null;

        //    //Assert
        //    loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        //    changePassResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        //    var responseProblem = await changePassResponse.GetProblemDetailsAsync();
        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Unauthorized");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        //    responseProblem?.Message.Should().Contain("Email not confirmed or login, email, password is invalid");
        //}

        //[Fact]
        //public async Task ChangePassword_ReturnForbiden_WhenChangeIsSuspended()
        //{
        //    //Arrange
        //    string loginUri = "/api/Auth/login";
        //    string changePassUri = "/api/Users/password/change";
        //    var changePassword = new ChangeUserPasswordDto
        //    {
        //        Password = "AAAAAAAAAAAAAA",
        //        NewPassword = "AAaaa1!1"
        //    };
        //    var login = new LoginDto
        //    {
        //        EmailOrLogin = DbSeed.User.User10.Email,
        //        Password = DbSeed.User.User10.Password
        //    };

        //    //Act
        //    _client.DefaultRequestHeaders.Authorization = null;

        //    var loginResponse = await _client
        //        .PostAsJsonAsync(
        //            loginUri,
        //            login);
        //    var jwt = await loginResponse.GetTokenAsync();

        //    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        //        "Bearer",
        //        jwt!.AccessToken);

        //    for (int i = 0; i < 4; i++)
        //    {
        //        await _client.PostAsJsonAsync(
        //            changePassUri,
        //            changePassword);
        //    }
        //    var changePassResponse = await _client
        //        .PostAsJsonAsync(
        //            changePassUri,
        //            changePassword);

        //    _client.DefaultRequestHeaders.Authorization = null;

        //    //Assert
        //    loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        //    changePassResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        //    var responseProblem = await changePassResponse.GetProblemDetailsAsync();
        //    responseProblem.Should().NotBeNull();
        //    responseProblem?.Title.Should().Be("Forbidden");
        //    responseProblem?.StatusCode.Should().Be(StatusCodes.Status403Forbidden);
        //    responseProblem?.Message.Should().Contain("Password change has been suspended");
        //}

        //[Fact]
        //public async Task ChangePassword_ReturnNoContent()
        //{
        //    //Arrange
        //    string loginUri = "/api/Auth/login";
        //    string changePassUri = "/api/Users/password/change";
        //    var changePassword = new ChangeUserPasswordDto
        //    {
        //        Password = DbSeed.User.User11.Password,
        //        NewPassword = "AAaaa1!1"
        //    };
        //    var login = new LoginDto
        //    {
        //        EmailOrLogin = DbSeed.User.User11.Email,
        //        Password = DbSeed.User.User11.Password
        //    };

        //    //Act
        //    _client.DefaultRequestHeaders.Authorization = null;

        //    var loginResponse = await _client
        //        .PostAsJsonAsync(
        //            loginUri,
        //            login);
        //    var jwt = await loginResponse.GetTokenAsync();

        //    _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        //        "Bearer",
        //        jwt!.AccessToken);

        //    var changePassResponse = await _client
        //        .PostAsJsonAsync(
        //            changePassUri,
        //            changePassword);

        //    _client.DefaultRequestHeaders.Authorization = null;

        //    //Assert
        //    loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        //    changePassResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        //}
    }
}
