using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Services.AuthServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class UserAppServiceTests
    {
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly ILogger<UserAppService> _logger;

        public UserAppServiceTests()
        {
            if (_config == null)
            {
                var inMemoryStringSettings = new Dictionary<string, string>
                {
                    {"Application:PasswordPepper", "dummy-password-pepper"},
                    {"Application:SuspencionInMinutes", "15"},
                    {"Jwt:SecretKey", "this-is-super-secure-and-long-enough-jwt-secret-key"},
                    {"Jwt:ExpiriationInDays", "1"},
                    {"Jwt:Issuer", "localhost"},
                    {"Jwt:Audience", "localhost"},
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemoryStringSettings)
                    .Build();
            }

            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new UserMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }

            if (_logger == null)
            {
                _logger = new LoggerFactory().CreateLogger<UserAppService>();
            }
        }

        [Fact]
        public async Task AuthenticateUserAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                new TokenAuthService(
                    new TokenRepository(tokenDbContext),
                    _config),
                new UserRepository(mainDbContext));

            //Act
            var result = await userAppService.AuthenticateUserAsync(
                new LoginDto
                {
                    EmailOrLogin = "AAAA",
                    Password = "B"
                });

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task AuthenticateUserAsync_ReturnsEmailNotConfirmedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                new TokenAuthService(
                    new TokenRepository(tokenDbContext),
                    _config),
                new UserRepository(mainDbContext));

            //Act
            var result = await userAppService.AuthenticateUserAsync(
                new LoginDto
                {
                    EmailOrLogin = DbSeed.User.User6.Email,
                    Password = DbSeed.User.User6.Password
                });

            //Assert
            result.Status.Should().Be(Status.EMAIL_NOT_CONFIRMED);
        }

        [Fact]
        public async Task AuthenticateUserAsync_ReturnsSuspendedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                new TokenAuthService(
                    new TokenRepository(tokenDbContext),
                    _config),
                new UserRepository(mainDbContext));

            //Act
            for (var i = 0; i <= 4; i++)
            {
                await userAppService.AuthenticateUserAsync(
                     new LoginDto
                     {
                         EmailOrLogin = DbSeed.User.User5.Email,
                         Password = DbSeed.User.User5.Password.ToUpper()
                     });
            }
            var result = await userAppService.AuthenticateUserAsync(
                new LoginDto
                {
                    EmailOrLogin = DbSeed.User.User5.Email,
                    Password = DbSeed.User.User5.Password.ToUpper()
                });

            //Assert
            result.Status.Should().Be(Status.SUSPENDED);
        }

        [Fact]
        public async Task AuthenticateUserAsync_ReturnsUnauthenticatedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                new TokenAuthService(
                    new TokenRepository(tokenDbContext),
                    _config),
                new UserRepository(mainDbContext));

            //Act
            var result = await userAppService.AuthenticateUserAsync(
                new LoginDto
                {
                    EmailOrLogin = DbSeed.User.User5.Email,
                    Password = DbSeed.User.User5.Password.ToUpper()
                });

            //Assert
            result.Status.Should().Be(Status.UNAUTHENTICATED);
        }

        [Fact]
        public async Task RefreshUserTokensAsync_ReturnsNotFoundStatusWhenEmailNotExistInToken()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenAuthService = new TokenAuthService(
                 new TokenRepository(tokenDbContext),
                _config);
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                tokenAuthService,
                new UserRepository(mainDbContext));
            string accessToken = tokenAuthService.CreateAccessToken(new UserDto
            {
                Id = Guid.NewGuid(),
                Email = "",
                Login = "Test5"
            }).Result!;
            string refreshToken = tokenAuthService.CreateRefreshToken().Result!;

            //Act
            var result = await userAppService.RefreshUserTokensAsync(
                new JwtDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Expires = 0
                });

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task RefreshUserTokensAsync_ReturnsNotFoundStatusWhenEmailNotExistInDb()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenAuthService = new TokenAuthService(
                 new TokenRepository(tokenDbContext),
                _config);
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                tokenAuthService,
                new UserRepository(mainDbContext));
            string accessToken = tokenAuthService.CreateAccessToken(new UserDto
            {
                Id = Guid.NewGuid(),
                Email = "TestUser@mail.com",
                Login = "Test5"
            }).Result!;
            string refreshToken = tokenAuthService.CreateRefreshToken().Result!;

            //Act
            var result = await userAppService.RefreshUserTokensAsync(
                new JwtDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Expires = 0
                });

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task RefreshUserTokensAsync_ReturnsForbiddenStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenAuthService = new TokenAuthService(
                 new TokenRepository(tokenDbContext),
                _config);
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                tokenAuthService,
                new UserRepository(mainDbContext));
            string accessToken = tokenAuthService.CreateAccessToken(new UserDto
            {
                Id = DbSeed.User.User4.Id,
                Email = DbSeed.User.User4.Email,
                Login = DbSeed.User.User4.Login
            }).Result!;
            string refreshToken = tokenAuthService.CreateRefreshToken().Result!;

            //Act
            var result = await userAppService.RefreshUserTokensAsync(
                new JwtDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    Expires = 0
                });

            //Assert
            result.Status.Should().Be(Status.FORBIDDEN);
        }

        [Fact]
        public async Task RefreshUserTokensAsync_ReturnsInvalidRefreshTokenStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var tokenDbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenAuthService = new TokenAuthService(
                 new TokenRepository(tokenDbContext),
                _config);
            var userAppService = new UserAppService(
                _logger,
                _mapper,
                _config,
                tokenAuthService,
                new UserRepository(mainDbContext));
            string accessToken = tokenAuthService.CreateAccessToken(new UserDto
            {
                Id = DbSeed.User.User7.Id,
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login
            }).Result!;
            string refreshToken = tokenAuthService.CreateRefreshToken().Result!;

            //Act
            var result = await userAppService.RefreshUserTokensAsync(
                new JwtDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken.Remove(refreshToken.Length / 2),
                    Expires = 0
                });

            //Assert
            result.Status.Should().Be(Status.INVALID_REFRESH_TOKEN);
        }
    }
}
