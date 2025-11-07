using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AuthServices;
using BudgetTracker.Services.EmailServices;
using BudgetTracker.Services.EmailServices.Interfaces;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BudgetTracker.Tests.UnitTests.Services.AuthServices
{
    public class AuthServiceTests
    {
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        private readonly ILogger<AuthorizationService> _logger;
        private readonly IDataProtectionProvider _dp;
        private readonly IEmailService _emailService;

        public AuthServiceTests()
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
                    {"Application:Smtp:UseSmtp", "false"},
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemoryStringSettings!)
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
                _logger = new LoggerFactory().CreateLogger<AuthorizationService>();
            }

            if (_dp == null)
            {
                _dp = new EphemeralDataProtectionProvider().CreateProtector("TotpSecrets.v1");
            }

            if (_emailService == null)
            {
                _emailService = new EmailService(_config);
            }
        }

        [Fact]
        public async Task AuthenticateUserAsync_ReturnsNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();

            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            //Act
            var result = await authService.AuthenticateUserAsync(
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
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            //Act
            var result = await authService.AuthenticateUserAsync(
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
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var tokenAuthService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            //Act
            for (var i = 0; i <= 4; i++)
            {
                await tokenAuthService.AuthenticateUserAsync(
                     new LoginDto
                     {
                         EmailOrLogin = DbSeed.User.User5.Email,
                         Password = DbSeed.User.User5.Password.ToUpper()
                     });
            }
            var result = await tokenAuthService.AuthenticateUserAsync(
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
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            //Act
            var result = await authService.AuthenticateUserAsync(
                new LoginDto
                {
                    EmailOrLogin = DbSeed.User.User5.Email,
                    Password = DbSeed.User.User5.Password.ToUpper()
                });

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
        }

        [Fact]
        public async Task RefreshUserTokensAsync_ReturnsNotFoundStatusWhenEmailNotExistInToken()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var tokenHandler = new TokenHandler(_config);
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = Guid.NewGuid(),
                Email = "",
                Login = "Test5"
            });
            string refreshToken = tokenHandler.CreateRefreshToken();

            //Act
            var result = await authService.RefreshUserTokensAsync(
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
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var tokenHandler = new TokenHandler(_config);
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = Guid.NewGuid(),
                Email = "TestUser@mail.com",
                Login = "Test5"
            });
            string refreshToken = tokenHandler.CreateRefreshToken();

            //Act
            var result = await authService.RefreshUserTokensAsync(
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
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var tokenHandler = new TokenHandler(_config);
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User4.Id,
                Email = DbSeed.User.User4.Email,
                Login = DbSeed.User.User4.Login
            });
            string refreshToken = tokenHandler.CreateRefreshToken();

            //Act
            var result = await authService.RefreshUserTokensAsync(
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
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var tokenHandler = new TokenHandler(_config);
            string accessToken = tokenHandler.CreateAccessToken(new GetUserDto
            {
                Id = DbSeed.User.User7.Id,
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login
            });
            string refreshToken = tokenHandler.CreateRefreshToken();

            //Act
            var result = await authService.RefreshUserTokensAsync(
                new JwtDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken.Remove(refreshToken.Length / 2),
                    Expires = 0
                });

            //Assert
            result.Status.Should().Be(Status.INVALID_REFRESH_TOKEN);
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldSuccessFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var userToReset = new ResetPasswordDto
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login
            };

            //Act
            var result = await authService
                .ResetPasswordAsync(userToReset);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldReturnNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var userToReset = new ResetPasswordDto
            {
                Email = Guid.NewGuid().ToString(),
                Login = DbSeed.User.User7.Login
            };

            //Act
            var result = await authService
                .ResetPasswordAsync(userToReset);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldReturnUnauthenticatedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var userToReset = new ResetPasswordDto
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login.ToUpper()
            };

            //Act
            var result = await authService
                .ResetPasswordAsync(userToReset);

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
        }


        [Fact]
        public async Task ResetPasswordAsync_ShouldReturnSuspendedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var userToReset = new ResetPasswordDto
            {
                Email = DbSeed.User.User4.Email,
                Login = DbSeed.User.User4.Login
            };

            //Act
            var result = await authService
                .ResetPasswordAsync(userToReset);

            //Assert
            result.Status.Should().Be(Status.SUSPENDED);
        }

        [Fact]
        public async Task SetPasswordAsync_ReturnsNotFoundStatus_WhenChallangeNotExist()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var password = new SetPasswordDto
            {
                Email = "zzz@zz.z",
                Login = "zzzz",
                NewPassword = "zzzzz",
                ChallangePassword = "aa"
            };

            //Act
            var result = await authService
                .SetPasswordAsync(password);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task SetPasswordAsync_ReturnsExpiredStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.Expired.Email,
                Login = DbSeed.ChallangePassword.Expired.Login,
                NewPassword = "dupa",
                ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
            };

            //Act
            var result = await authService
                .SetPasswordAsync(password);

            //Assert
            result.Status.Should().Be(Status.EXPIRED);
        }

        [Fact]
        public async Task SetPasswordAsync_ReturnsUnauthorizedStatus_WhenChallangePassIsInvalid()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login,
                NewPassword = "dupa",
                ChallangePassword = "aaaaaa"
            };

            //Act
            var result = await authService
                .SetPasswordAsync(password);

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
        }

        [Fact]
        public async Task SetPasswordAsync_ReturnsUnauthorizedStatus_WhenEmailAndLoginNotMatch()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login.ToUpper(),
                NewPassword = "dupa",
                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
            };

            //Act
            var result = await authService
                .SetPasswordAsync(password);

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
        }

        [Fact]
        public async Task SetPasswordAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login,
                NewPassword = "dupa",
                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
            };

            //Act
            var result = await authService
                .SetPasswordAsync(password);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task AuthenticateUserAsync_ReturnsSuccessVerifyOtpStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userRepository = new UserRepository(mainDbContext);
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                userRepository,
                _mapper,
                _emailService,
                _dp,
                _config);
            var verifyOtp = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User13.Login,
                Password = DbSeed.User.User13.Password
            };

            //Act
            var user = await userRepository
                .GetUserByEmailOrLogin(verifyOtp.EmailOrLogin);
            user!.IsEnabled2Fa = true;
            var userUpdateResult = await userRepository.UpdateUserDataAsync(user);

            var result = await authService.AuthenticateUserAsync(verifyOtp);

            //Assert
            userUpdateResult.Should().BeTrue();
            result.Status.Should().Be(Status.SUCCESS_VERIFY_OTP);
        }

        [Fact]
        public async Task VerifyOtpAsyncp_ReturnsNotFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);
            var verifyOtp = new VerifyDto
            {
                EmailOrLogin = "taaaaaa@aa.aa",
                Code = "000000"
            };

            //Act
            var result = await authService.VerifyOtpAsync(verifyOtp);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task VerifyOtpAsync_ReturnsEntityFailureStatusWhen2FaIsNotEnabled()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                new UserRepository(mainDbContext),
                _mapper,
                _emailService,
                _dp,
                _config);
            var verifyOtp = new VerifyDto
            {
                EmailOrLogin = DbSeed.User.User7.Login.ToUpper(),
                Code = "000000"
            };

            //Act
            var result = await authService.VerifyOtpAsync(verifyOtp);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task VerifyOtp_ReturnsOtpInvalidCodeStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userRepository = new UserRepository(mainDbContext);
            var authService = new AuthorizationService(
                _logger,
                new AuthorizationRepository(authDbContext),
                userRepository,
                _mapper,
                _emailService,
                _dp,
                _config);
            var verifyOtp = new VerifyDto
            {
                EmailOrLogin = DbSeed.User.User7.Login,
                Code = null
            };

            //Act
            var user = await userRepository
                .GetUserByEmailOrLogin(verifyOtp.EmailOrLogin);
            user!.IsEnabled2Fa = true;
            user!.TotpSecret = "sadasdasdasd";
            var updateUserResult = await userRepository.UpdateUserDataAsync(user);

            var result = await authService.VerifyOtpAsync(verifyOtp);

            //Assert
            updateUserResult.Should().BeTrue();
            result.Status.Should().Be(Status.OTP_INVALID_CODE);
        }
    }
}
