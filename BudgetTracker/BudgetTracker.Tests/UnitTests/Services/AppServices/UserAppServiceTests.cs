using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.MapperProfiles.Authorization;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Services.EmailServices;
using BudgetTracker.Services.EmailServices.Interfaces;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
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
                    {"Application:IsDev", "true"},
                    {"Jwt:SecretKey", "super-long-and-dummy-secret-key-because-it-is-needed"},
                    {"Jwt:ExpiriationInDays", "1"},
                    {"Jwt:Issuer", "localhost"},
                    {"Jwt:Audience", "localhost"},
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
                    cfg.AddProfile(new AuthMapperProfile());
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
        public async Task InitializeUserRegistrationAsync_ReturnsConflictStatusWhenEmailExist()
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
                .InitializeUserRegistrationAsync(registerForm);

            //Assert
            result.Status.Should().Be(Status.CONFLICT);
        }

        [Fact]
        public async Task InitializeUserRegistrationAsync_ReturnsConflictStatusWhenLoginExist()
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
                .InitializeUserRegistrationAsync(registerForm);

            //Assert
            result.Status.Should().Be(Status.CONFLICT);
        }

        [Fact]
        public async Task InitializeUserRegistrationAsync_ReturnsSuccessStatus()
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
                .InitializeUserRegistrationAsync(registerForm);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task ConfirmUserRegistrationAsync_ShouldReturnNotFoundStatusWhenNoDataProvided()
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
                Email = "",
                Code = "000000000"
            };

            //Act
            var result = await userAppService
                .CompleteUserRegistrationAsync(
                    challangeMail);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }
        [Fact]
        public async Task ConfirmUserRegistrationAsync_ShouldReturnNotFoundStatusWhenUserNotExist()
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

            //Act
            var result = await userAppService
                .CompleteUserRegistrationAsync(challangeMail);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ConfirmUserRegistrationAsync_ShouldSuccessStatus()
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
                .InitializeUserRegistrationAsync(registerForm);
            var challangeMailEntity = await authRepository
                .GetChallangeEmailAsync(registerForm.Email);

            var challangeMail = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = challangeMailEntity!.ChallangeCode
            };

            var confirmResult = await userAppService
                .CompleteUserRegistrationAsync(challangeMail);

            //Assert
            confirmResult.Status.Should().Be(Status.SUCCESS);
        }

        [Fact]
        public async Task ConfirmUserRegistrationAsync_ShouldEmailNotConfirmedStatus()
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
                .InitializeUserRegistrationAsync(registerForm);

            var challangeMail = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = "102030405"
            };

            var confirmResult = await userAppService
                .CompleteUserRegistrationAsync(challangeMail);

            //Assert
            registerResult.Status.Should().Be(Status.SUCCESS);
            confirmResult.Status.Should().Be(Status.EMAIL_NOT_CONFIRMED);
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

            //Act
            var result = await userAppService.ResendEmailCodeAsync("z@Z.zz");

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task ResendEmailCodeAsync_ShouldReturnNotFoundStatusWhenNoPendingCode()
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

            //Act
            var result = await userAppService.ResendEmailCodeAsync(DbSeed.User.User1.Email);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        //[Fact]
        //public async Task InitializeResetUserPasswordAsync_ShouldSuccessFoundStatus()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var userToReset = new ResetPasswordDto
        //    {
        //        Email = DbSeed.User.User7.Email,
        //        Login = DbSeed.User.User7.Login
        //    };

        //    //Act
        //    var result = await userAppService
        //        .InitializeResetUserPasswordAsync(userToReset);

        //    //Assert
        //    result.Status.Should().Be(Status.SUCCESS);
        //}

        //[Fact]
        //public async Task InitializeResetUserPasswordAsync_ShouldReturnNotFoundStatus()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var userToReset = new ResetPasswordDto
        //    {
        //        Email = Guid.NewGuid().ToString(),
        //        Login = DbSeed.User.User7.Login
        //    };

        //    //Act
        //    var result = await userAppService
        //        .InitializeResetUserPasswordAsync(userToReset);

        //    //Assert
        //    result.Status.Should().Be(Status.UNAUTHORIZED);
        //}

        //[Fact]
        //public async Task InitializeResetUserPasswordAsync_ShouldReturnUnauthenticatedStatus()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var userToReset = new ResetPasswordDto
        //    {
        //        Email = DbSeed.User.User7.Email,
        //        Login = DbSeed.User.User7.Login.ToUpper()
        //    };

        //    //Act
        //    var result = await userAppService
        //        .InitializeResetUserPasswordAsync(userToReset);

        //    //Assert
        //    result.Status.Should().Be(Status.UNAUTHORIZED);
        //}


        //[Fact]
        //public async Task InitializeResetUserPasswordAsync_ShouldReturnSuspendedStatus()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var userToReset = new ResetPasswordDto
        //    {
        //        Email = DbSeed.User.User4.Email,
        //        Login = DbSeed.User.User4.Login
        //    };

        //    //Act
        //    var result = await userAppService
        //        .InitializeResetUserPasswordAsync(userToReset);

        //    //Assert
        //    result.Status.Should().Be(Status.SUSPENDED);
        //}

        //[Fact]
        //public async Task ConfirmResetUserPasswordAsync_ReturnsNotFoundStatus_WhenChallangeNotExist()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var password = new NewPasswordDto
        //    {
        //        Email = "zzz@zz.z",
        //        Login = "zzzz",
        //        NewPassword = "zzzzz",
        //        ChallangePassword = "aa"
        //    };

        //    //Act
        //    var result = await userAppService
        //        .ConfirmResetUserPasswordAsync(password);

        //    //Assert
        //    result.Status.Should().Be(Status.NOT_FOUND);
        //}

        //[Fact]
        //public async Task ConfirmResetUserPasswordAsync_ReturnsExpiredStatus()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var password = new NewPasswordDto
        //    {
        //        Email = DbSeed.ChallangePassword.Expired.Email,
        //        Login = DbSeed.ChallangePassword.Expired.Login,
        //        NewPassword = "dupa",
        //        ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
        //    };

        //    //Act
        //    var result = await userAppService
        //        .ConfirmResetUserPasswordAsync(password);

        //    //Assert
        //    result.Status.Should().Be(Status.EXPIRED);
        //}

        //[Fact]
        //public async Task ConfirmResetUserPasswordAsync_ReturnsUnauthorizedStatus_WhenChallangePassIsInvalid()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var password = new NewPasswordDto
        //    {
        //        Email = DbSeed.ChallangePassword.NotExpired.Email,
        //        Login = DbSeed.ChallangePassword.NotExpired.Login,
        //        NewPassword = "dupa",
        //    };

        //    //Act
        //    var result = await userAppService
        //        .ConfirmResetUserPasswordAsync(password);

        //    //Assert
        //    result.Status.Should().Be(Status.UNAUTHORIZED);
        //}

        //[Fact]
        //public async Task ConfirmResetUserPasswordAsync_ReturnsUnauthorizedStatus_WhenEmailAndLoginNotMatch()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var password = new ResetPasswordDto
        //    {
        //        Email = DbSeed.ChallangePassword.NotExpired.Email,
        //        Login = DbSeed.ChallangePassword.NotExpired.Login.ToUpper(),
        //        NewPassword = "dupa",
        //    };

        //    //Act
        //    var result = await userAppService
        //        .ConfirmResetUserPasswordAsync(password.Email, ":");

        //    //Assert
        //    result.Status.Should().Be(Status.UNAUTHORIZED);
        //}

        //[Fact]
        //public async Task ConfirmResetUserPasswordAsync_ReturnsSuccessStatus()
        //{
        //    //Arrange
        //    var mainDbContext = await new InMemoryContext()
        //        .GetMainDatabaseContextAsync();
        //    var authDbContext = await new InMemoryContext()
        //        .GetAuthDatabaseContextAsync();
        //    var authRepository = new AuthorizationRepository(authDbContext);
        //    var userAppService = new UserAppService(
        //        _config,
        //        new UserRepository(mainDbContext),
        //        authRepository,
        //        _mapper,
        //        _emailService,
        //        _logger);

        //    var password = new ResetPasswordDto
        //    {
        //        Email = DbSeed.ChallangePassword.NotExpired.Email,
        //        Login = DbSeed.ChallangePassword.NotExpired.Login,
        //        NewPassword = "dupa",
        //    };

        //    //Act
        //    var result = await userAppService
        //        .ConfirmResetUserPasswordAsync(password.Email, ":");

        //    //Assert
        //    result.Status.Should().Be(Status.SUCCESS);
        //}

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

        [Fact]
        public async Task InitializeUserEmailChangeAsync_ReturnsNotFoundStatus_WhenJwtNotPresent()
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
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "AAA@aa.aa",
                Password = "AAAaaa11!!"
            };

            var httpContext = new DefaultHttpContext();

            //Act
            var result = await userAppService
                .InitializeUserEmailChangeAsync(changeEmailForm, httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task InitializeUserEmailChangeAsync_ReturnsUnauthorizedStatus_WhenUserNotExist()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userRepository = new UserRepository(mainDbContext);
            var userAppService = new UserAppService(
                _config,
                userRepository,
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);
            var user = new GetUserDto
            {
                Id = DbSeed.User.User3.Id,
                Email = DbSeed.User.User3.Email,
                Login = DbSeed.User.User3.Login
            };
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "AAA@aa.aa",
                Password = DbSeed.User.User3.Password
            };

            //Act
            var accessToken = tokenHandler.CreateAccessToken(user);
            var requestCookies = new Dictionary<string, string>
            {
                { "AccessToken", accessToken }
            };
            httpContext.Request.Cookies = new TestRequestCookieCollection(requestCookies);

            var userEntity = await userRepository.GetUserByEmailOrLogin(user.Email);
            userEntity!.Email = "AAAAAAA@AAAAA.aaa";
            await userRepository.UpdateUserDataAsync(userEntity);

            var result = await userAppService
                .InitializeUserEmailChangeAsync(changeEmailForm, httpContext);

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task ConfirmUserEmailChangeAsync_ReturnsNotFoundStatus_WhenJwtNotPresent()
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
                .CompleteUserEmailChangeAsync("111222333", httpContext);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task ConfirmUserEmailChangeAsync_ReturnsUnauthorizedStatus_WhenUserNotExist()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userRepository = new UserRepository(mainDbContext);
            var userAppService = new UserAppService(
                _config,
                userRepository,
                new AuthorizationRepository(authDbContext),
                _mapper,
                _emailService,
                _logger);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);
            var user = new GetUserDto
            {
                Id = DbSeed.User.User3.Id,
                Email = DbSeed.User.User3.Email,
                Login = DbSeed.User.User3.Login
            };
            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "AAA@aa.aa",
                Password = DbSeed.User.User3.Password
            };

            //Act
            var accessToken = tokenHandler.CreateAccessToken(user);
            var requestCookies = new Dictionary<string, string>
            {
                { "AccessToken", accessToken }
            };
            httpContext.Request.Cookies = new TestRequestCookieCollection(requestCookies);

            var userEntity = await userRepository.GetUserByEmailOrLogin(user.Email);
            userEntity!.Email = "AAAAAAA@AAAAA.aaa";
            await userRepository.UpdateUserDataAsync(userEntity);

            var result = await userAppService
                .CompleteUserEmailChangeAsync("111333111", httpContext);

            //Assert
            result.Status.Should().Be(Status.UNAUTHORIZED);
            result.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task ConfirmUserEmailChangeAsync_ReturnsExpiredStatus_WhenChallangeExpired()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userRepository = new UserRepository(mainDbContext);
            var authRepositroy = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                userRepository,
                authRepositroy,
                _mapper,
                _emailService,
                _logger);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);
            var registerForm = new RegisterUserDto
            {
                Email = "myTest@op.pl",
                Login = "MyTest",
                Password = "aaaAAA11!"
            };
            var confirmUser = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = DbSeed.MockCode
            };

            //Act
            var registerInitializeResult = userAppService
                .InitializeUserRegistrationAsync(registerForm);
            var registerCompleteResult = userAppService
                .CompleteUserRegistrationAsync(confirmUser);

            var userEntity = await userRepository
                .GetUserByEmailOrLogin(registerForm.Email);
            var user = new GetUserDto
            {
                Id = userEntity!.Id,
                Email = registerForm.Email,
                Login = registerForm.Login
            };
            var accessToken = tokenHandler.CreateAccessToken(user);
            var requestCookies = new Dictionary<string, string>
            {
                { "AccessToken", accessToken }
            };
            httpContext.Request.Cookies = new TestRequestCookieCollection(requestCookies);

            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "AAA@aa.aa",
                Password = registerForm.Password
            };
            var initializeChangeEmailResult = await userAppService
                .InitializeUserEmailChangeAsync(changeEmailForm, httpContext);

            var challangeEntity = await authRepositroy.GetChallangeEmailAsync(user.Email);
            challangeEntity!.ExpiriationDate = DateTime.Now;
            await authRepositroy.UpdateChallangeEmailAsync(challangeEntity);
            var confirmResult = await userAppService
                .CompleteUserEmailChangeAsync(DbSeed.MockCode, httpContext);

            //Assert
            confirmResult.Status.Should().Be(Status.EXPIRED);
            confirmResult.Message.Should().NotBeEmpty();
        }

        [Fact]
        public async Task ConfirmUserEmailChangeAsync_ReturnsInvalidOperationStatus()
        {
            // Arrange
            var mainDbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var authDbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var userRepository = new UserRepository(mainDbContext);
            var authRepositroy = new AuthorizationRepository(authDbContext);
            var userAppService = new UserAppService(
                _config,
                userRepository,
                authRepositroy,
                _mapper,
                _emailService,
                _logger);
            var httpContext = new DefaultHttpContext();
            var tokenHandler = new TokenHandler(_config);
            var registerForm = new RegisterUserDto
            {
                Email = "myTest@op.pl",
                Login = "MyTest",
                Password = "aaaAAA11!"
            };
            var confirmUser = new ChallangeEmailDto
            {
                Email = registerForm.Email,
                Code = DbSeed.MockCode
            };

            //Act
            var registerInitializeResult = userAppService
                .InitializeUserRegistrationAsync(registerForm);
            var registerCompleteResult = userAppService
                .CompleteUserRegistrationAsync(confirmUser);

            var userEntity = await userRepository
                .GetUserByEmailOrLogin(registerForm.Email);
            var user = new GetUserDto
            {
                Id = userEntity!.Id,
                Email = registerForm.Email,
                Login = registerForm.Login
            };
            var accessToken = tokenHandler.CreateAccessToken(user);
            var requestCookies = new Dictionary<string, string>
            {
                { "AccessToken", accessToken }
            };
            httpContext.Request.Cookies = new TestRequestCookieCollection(requestCookies);

            var changeEmailForm = new ChangeUserEmailDto
            {
                Email = "AAA@aa.aa",
                Password = registerForm.Password
            };
            var initializeChangeEmailResult = await userAppService
                .InitializeUserEmailChangeAsync(changeEmailForm, httpContext);

            var challangeEntity = await authRepositroy.GetChallangeEmailAsync(user.Email);
            challangeEntity!.NewEmail = null;
            await authRepositroy.UpdateChallangeEmailAsync(challangeEntity);
            var confirmResult = await userAppService
                .CompleteUserEmailChangeAsync(DbSeed.MockCode, httpContext);

            //Assert
            confirmResult.Status.Should().Be(Status.INVALID_OPERATION);
            confirmResult.Message.Should().NotBeEmpty();
        }
    }
}
