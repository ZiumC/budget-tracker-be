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
    public class TwoStepAuthenticationTests : IntegrationTestBase
    {
        public TwoStepAuthenticationTests(FunctionalWebApplicationFactory<Program> factory) : base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOtpIsInvalid()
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

            var enableResponse = await _client
                .PostAsJsonAsync($"{enable2faUri}?code=000000", "");

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problemDetails = await enableResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Bad Request");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            problemDetails?.Message.Should().Be("Invalid code");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenOtpIsAlreadyActive()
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

            var firstEnableResponse = await _client
                .PostAsJsonAsync($"{enable2faUri}?code={code}", "");

            var secondEnableResponse = await _client
                .PostAsJsonAsync($"{enable2faUri}?code={code}", "");

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            firstEnableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            secondEnableResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problemDetails = await secondEnableResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Bad Request");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            problemDetails?.Message.Should().Be("One Time Password is already acrive");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenOtpWasNotEnrolled()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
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

            var enableResponse = await _client
                .PostAsJsonAsync($"{enable2faUri}?code=000000", "");

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var problemDetails = await enableResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Not Found");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            problemDetails?.Message.Should().Be("No pending 2FA");
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenUserEnable2fa()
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

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNoContent_WhenDisables2fa()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string enroll2faUri = "/api/Auth/2fa/enroll";
            string enable2faUri = "/api/Auth/2fa/enable";
            string disable2faUri = "/api/Auth/2fa/disable";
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

            var disableResponse = await _client
                .PostAsJsonAsync($"{disable2faUri}?code={code}", "");

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            disableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_When2faIsDisabled()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string disable2faUri = "/api/Auth/2fa/disable";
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

            var disableResponse = await _client
                .PostAsJsonAsync($"{disable2faUri}?code=123456", "");

            _client.DefaultRequestHeaders.Authorization = null;

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            disableResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problemDetails = await disableResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Bad Request");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            problemDetails?.Message.Should().Be("One Time Password is already disabled");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenUserHasDisabled2FaOnOtpVerify()
        {
            //Arrange
            string verifyOtpUri = "/api/Auth/2fa/verify-otp";
            var verifyDto = new VerifyDto
            {
                EmailOrLogin = DbSeed.User.User11.Login,
                Code = "000222"
            };

            //Act
            var verifyOtpResponse = await _client
                .PostAsJsonAsync(verifyOtpUri, verifyDto);

            //Assert
            verifyOtpResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problemDetails = await verifyOtpResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Bad Request");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            problemDetails?.Message.Should().Be("One Time Password is not enabled");
        }

        [Fact]
        public async Task Should_ReturnUnauthorized_WhenUserNotExistOnOtpVerify()
        {
            //Arrange
            string verifyOtpUri = "/api/Auth/2fa/verify-otp";
            var verifyDto = new VerifyDto
            {
                EmailOrLogin = "AAAA@aa.aa",
                Code = "000222"
            };

            //Act
            var verifyOtpResponse = await _client
                .PostAsJsonAsync(verifyOtpUri, verifyDto);

            //Assert
            verifyOtpResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var problemDetails = await verifyOtpResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Unauthorized");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenVerifyOtpIsInvalid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string enroll2faUri = "/api/Auth/2fa/enroll";
            string enable2faUri = "/api/Auth/2fa/enable";
            string verifyOtpUri = "/api/Auth/2fa/verify-otp";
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

            var verifyOtpResponse = await _client
                .PostAsJsonAsync(verifyOtpUri, new VerifyDto
                {
                    EmailOrLogin = loginCreditionals.EmailOrLogin,
                    Code = "000222"
                });

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            login2FaResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            verifyOtpResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var problemDetails = await verifyOtpResponse.GetProblemDetailsAsync();
            problemDetails.Should().NotBeNull();
            problemDetails?.Title.Should().Be("Bad Request");
            problemDetails?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            problemDetails?.Message.Should().Be("Invalid code");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenUserCredentialsAreValid()
        {
            //Arrange
            string loginUri = "/api/Auth/login";
            string enroll2faUri = "/api/Auth/2fa/enroll";
            string enable2faUri = "/api/Auth/2fa/enable";
            string verifyOtpUri = "/api/Auth/2fa/verify-otp";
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

            var verifyOtpResponse = await _client
                .PostAsJsonAsync(verifyOtpUri, new VerifyDto
                {
                    EmailOrLogin = loginCreditionals.EmailOrLogin,
                    Code = code
                });

            //Assert
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enrollResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            enableResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            login2FaResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
            verifyOtpResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
