using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AuthServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.UnitTests.Services.AuthServices
{
    public class TokenAuthServiceTests
    {
        private readonly IConfiguration _config;

        public TokenAuthServiceTests()
        {
            if (_config == null)
            {
                var inMemoryStringSettings = new Dictionary<string, string>
                {
                    {"Jwt:SecretKey", "this-is-a-very-special-secret-dummy-key"},
                    {"Jwt:ExpiriationInDays","1"},
                    {"Jwt:Issuer", "localhost"},
                    {"Jwt:Audience", "localhost"}
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemoryStringSettings)
                    .Build();
            }
        }

        [Fact]
        public async Task CreateRefreshToken_CreatesRefreshToken()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenAuthService = new TokenAuthService(
                new TokenRepository(dbContext),
                _config);

            //Act
            var refreshToken = tokenAuthService.CreateRefreshToken();

            //Assert
            refreshToken.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task CreateAccessToken_CreatesAccessToken()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenAuthService = new TokenAuthService(
                new TokenRepository(dbContext),
                _config);
            var userDto = new UserDto
            {
                Id = Guid.NewGuid(),
                Email = "te@te.tt",
                Login = "te",
                IsEmailConfirmed = true
            };

            //Act
            var accessToken = tokenAuthService
                .CreateAccessToken(userDto);

            //Assert
            accessToken.Status.Should().Be(Status.SUCCESS);
        }

    }
}
