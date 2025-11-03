using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AuthServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.UnitTests.Services.AuthServices
{
    public class TotpServiceTests
    {
        private readonly IDataProtectionProvider _dp;
        private readonly IConfiguration _config;

        public TotpServiceTests()
        {
            if (_config == null)
            {
                var inMemoryStringSettings = new Dictionary<string, string>
                {
                    {"Application:Name", "Budget Tracker"},
                    {"Application:PasswordPepper", "dummy-password-pepper"},
                    {"Application:EmailChallangeValidInDays", "15"},
                    {"Jwt:SecretKey", "this-is-super-secure-and-long-enough-jwt-secret-key"},
                    {"Jwt:ExpiriationInDays", "1"},
                    {"Jwt:Issuer", "localhost"},
                    {"Jwt:Audience", "localhost"},
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemoryStringSettings)
                    .Build();
            }

            if (_dp == null)
            {
                _dp = new EphemeralDataProtectionProvider().CreateProtector("TotpSecrets.v1");
            }
        }

        [Fact]
        public async Task Entroll2FaAsync_ReturnsEntityFailureStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await totpService
                .Entroll2FaAsync(httpContext);

            //Assert
            result.Status.Should().Be(Status.ENTITY_FAILURE);
        }

        [Fact]
        public async Task Entroll2FaAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);

            //Act
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User11.Id,
                Email = DbSeed.User.User11.Email.ToUpper(),
                Login = DbSeed.User.User11.Login.ToUpper(),
                IsEmailConfirmed = true
            });
            httpContext.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            var result = await totpService.Entroll2FaAsync(httpContext);
            httpContext.Request.Headers["Authorization"] = "";

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task Entroll2FaAsync_ReturnsUnauthorizedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);

            //Act
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User10.Id,
                Email = DbSeed.User.User11.Email,
                Login = DbSeed.User.User11.Login,
                IsEmailConfirmed = true
            });
            httpContext.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            var result = await totpService.Entroll2FaAsync(httpContext);
            httpContext.Request.Headers["Authorization"] = "";

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
        }

        [Fact]
        public async Task Entroll2FaAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);

            //Act
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User11.Id,
                Email = DbSeed.User.User11.Email,
                Login = DbSeed.User.User11.Login,
                IsEmailConfirmed = true
            });
            httpContext.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            var result = await totpService.Entroll2FaAsync(httpContext);
            httpContext.Request.Headers["Authorization"] = "";

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task Enable2FaAsync_ReturnsEntityFailureStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await totpService
                .Enable2FaAsync(httpContext, "123456");

            //Assert
            result.Status.Should().Be(Status.ENTITY_FAILURE);
        }

        [Fact]
        public async Task Enable2FaAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);

            //Act
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User11.Id,
                Email = DbSeed.User.User11.Email.ToUpper(),
                Login = DbSeed.User.User11.Login.ToUpper(),
                IsEmailConfirmed = true
            });
            httpContext.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            var result = await totpService.Enable2FaAsync(httpContext, "123456");
            httpContext.Request.Headers["Authorization"] = "";

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task Enable2FaAsync_ReturnsOtpNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);

            //Act
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User11.Id,
                Email = DbSeed.User.User11.Email,
                Login = DbSeed.User.User11.Login,
                IsEmailConfirmed = true
            });
            httpContext.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            var result = await totpService.Enable2FaAsync(httpContext, "123456");
            httpContext.Request.Headers["Authorization"] = "";

            //Assert
            result.Status.Should().Be(Status.OTP_NOT_FOUND);
        }

        [Fact]
        public async Task Enable2FaAsync_ReturnsOtpInvalidCodeStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var totpService = new TotpService(
                _dp,
                new UserRepository(mainDbContext),
                _config);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);

            //Act
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User11.Id,
                Email = DbSeed.User.User11.Email,
                Login = DbSeed.User.User11.Login,
                IsEmailConfirmed = true
            });
            httpContext.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            var result = await totpService.Enable2FaAsync(httpContext, "123456");
            httpContext.Request.Headers["Authorization"] = "";

            //Assert
            result.Status.Should().Be(Status.OTP_NOT_FOUND);
        }
    }
}
