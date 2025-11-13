using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.Auth;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Services.EmailServices;
using BudgetTracker.Services.EmailServices.Interfaces;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class UserAppServiceTests
    {
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;
        private readonly ILogger<UserAppService> _logger;

        public UserAppServiceTests()
        {
            if (_config == null)
            {
                var inMemoryStringSettings = new Dictionary<string, string>
                 {
                     {"Application:PasswordPepper", "dummy-password-pepper"},
                     {"Application:EmailChallangeValidInMinutes", "30"},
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

            if (_emailService == null)
            {
                _emailService = new EmailService(_config);
            }

            if (_logger == null)
            {
                _logger = new LoggerFactory().CreateLogger<UserAppService>();
            }
        }


        [Fact]
        public async Task RegisterUserAccountAsync_ReturnsConflictStatusWhenEmailExist()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);

            var registerForm = new RegisterUserDto
            {
                Email = DbSeed.User.User7.Email,
                Login = Guid.NewGuid().ToString(),
                Password = Guid.NewGuid().ToString(),
            };

            //Act
            var result = await userAppService
                .RegisterUserAccountAsync(registerForm);

            //Assert
            result.Status.Should().Be(Status.CONFLICT);
        }

        [Fact]
        public async Task RegisterUserAccountAsync_ReturnsConflictStatusWhenLoginExist()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);

            var registerForm = new RegisterUserDto
            {
                Email = "AAAAAAAA@AAAA.aa",
                Login = DbSeed.User.User7.Login,
                Password = Guid.NewGuid().ToString(),
            };

            //Act
            var result = await userAppService
                .RegisterUserAccountAsync(registerForm);

            //Assert
            result.Status.Should().Be(Status.CONFLICT);
        }

        [Fact]
        public async Task RegisterUserAccountAsync_ReturnsSuccessStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);

            var registerForm = new RegisterUserDto
            {
                Email = "AAAAAAAA@AAAA.aa",
                Login = Guid.NewGuid().ToString(),
                Password = Guid.NewGuid().ToString(),
            };

            //Act
            var result = await userAppService
                .RegisterUserAccountAsync(registerForm);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task ConfirmUserEmailAsync_ShouldReturnNotFoundStatusWhenNoDataProvided()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);

            var challangeMail = new ChallangeEmailDto
            {
                Code = "000000000"
            };
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService
                .ConfirmUserEmailAsync(
                    challangeMail,
                    httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ConfirmUserEmailAsync_ShouldReturnNotFoundStatusWhenUserNotExistInHeader()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);

            var challangeMail = new ChallangeEmailDto
            {
                Code = "000000000"
            };
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["x-email-confirm"] = "z@Z.zz";

            //Act
            var result = await userAppService
                .ConfirmUserEmailAsync(
                    challangeMail,
                    httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ConfirmUserEmailAsync_ShouldReturnNotFoundStatusWhenUserNotExistInDto()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);

            var challangeMail = new ChallangeEmailDto
            {
                Email = "z@Z.zz",
                Code = "000000000"
            };
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService
                .ConfirmUserEmailAsync(
                    challangeMail,
                    httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ConfirmUserEmailAsync_ShouldSuccessStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var httpContext = new DefaultHttpContext();
            var registerForm = new RegisterUserDto
            {
                Email = "AAAAAAAA@AAAA.aa",
                Login = Guid.NewGuid().ToString(),
                Password = Guid.NewGuid().ToString(),
            };

            //Act
            var registerResult = await userAppService
                .RegisterUserAccountAsync(registerForm);
            var challangeMailEntity = await authRepository
                .GetChallangeEmailAsync(registerForm.Email);

            var challangeMail = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = challangeMailEntity!.ChallangeCode
            };

            var confirmResult = await userAppService
                .ConfirmUserEmailAsync(
                    challangeMail,
                    httpContext);

            //Assert
            confirmResult.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task ConfirmUserEmailAsync_ShouldEmailNotConfirmedStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var httpContext = new DefaultHttpContext();
            var registerForm = new RegisterUserDto
            {
                Email = "AAAAAAAA@AAAA.aa",
                Login = Guid.NewGuid().ToString(),
                Password = Guid.NewGuid().ToString(),
            };

            //Act
            var registerResult = await userAppService
                .RegisterUserAccountAsync(registerForm);

            var challangeMail = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = "102030405"
            };

            var confirmResult = await userAppService
                .ConfirmUserEmailAsync(
                    challangeMail,
                    httpContext);

            //Assert
            registerResult.Status.Should().Be(Status.SUCCESS);
            confirmResult.Status.Should().Be(Status.EMAIL_NOT_CONFIRMED);
        }

        [Fact]
        public async Task ResendEmailCodeAsync_ShouldReturnNotFoundStatusWhenEmailNotPresent()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService.ResendEmailCodeAsync(httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ResendEmailCodeAsync_ShouldReturnNotFoundStatusWhenUserNotExist()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["x-email-confirm"] = "z@Z.zz";

            //Act
            var result = await userAppService.ResendEmailCodeAsync(httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ResendEmailCodeAsync_ShouldReturnEntityFailureStatusWhenEmailIsConfirmed()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["x-email-confirm"] = DbSeed.User.User1.Email;

            //Act
            var result = await userAppService.ResendEmailCodeAsync(httpContext);

            //Assert
            result.Status.Should().Be(Status.ENTITY_FAILURE);
        }

        [Fact]
        public async Task ResetPasswordAsync_ShouldSuccessFoundStatus()
        {
            //Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var userToReset = new ResetPasswordDto
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var userToReset = new ResetPasswordDto
            {
                Email = Guid.NewGuid().ToString(),
                Login = DbSeed.User.User7.Login
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var userToReset = new ResetPasswordDto
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login.ToUpper()
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var userToReset = new ResetPasswordDto
            {
                Email = DbSeed.User.User4.Email,
                Login = DbSeed.User.User4.Login
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var password = new SetPasswordDto
            {
                Email = "zzz@zz.z",
                Login = "zzzz",
                NewPassword = "zzzzz",
                ChallangePassword = "aa"
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.Expired.Email,
                Login = DbSeed.ChallangePassword.Expired.Login,
                NewPassword = "dupa",
                ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login,
                NewPassword = "dupa",
                ChallangePassword = "aaaaaa"
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login.ToUpper(),
                NewPassword = "dupa",
                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
            };

            //Act
            var result = await userAppService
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
            var authRepository = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                authRepository,
                _mapper,
                _emailService,
                _logger);

            var password = new SetPasswordDto
            {
                Email = DbSeed.ChallangePassword.NotExpired.Email,
                Login = DbSeed.ChallangePassword.NotExpired.Login,
                NewPassword = "dupa",
                ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
            };

            //Act
            var result = await userAppService
                .SetPasswordAsync(password);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task ChangePasswordAsync_ReturnsValidationFailureStatus()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);
            var changePassword = new ChangeUserPasswordDto
            {
                Password = "AAaaa11!",
                NewPassword = "AAaaa11!"
            };
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService
                .ChangePasswordAsync(
                    changePassword,
                    httpContext);

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task ChangePasswordAsync_ReturnsNotFoundStatus_WhenJwtNotPresent()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);
            var changePassword = new ChangeUserPasswordDto
            {
                Password = "AAaaa11!",
                NewPassword = "aAaaa11!"
            };
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService
                .ChangePasswordAsync(
                    changePassword,
                    httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetUserProfileAsync_ReturnsNotFoundStatus_WhenJwtNotPresent()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userAppService = new UserAppService(
                _config,
                new UserRepository(mainDbContext),
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);
            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService
                .GetUserProfileAsync(httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Message.Should().NotBeEmpty();
        }
    }
}
