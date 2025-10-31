using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.UnitTests.Services.AppServices
{
    public class UserAppServiceTests
    {
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public UserAppServiceTests()
        {
            if (_config == null)
            {
                var inMemoryStringSettings = new Dictionary<string, string>
                 {
                     {"Application:PasswordPepper", "dummy-password-pepper"},
                     {"Application:ChallangeValidInDays", "1"},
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
        }

        [Fact]
        public async Task RegisterUserAccount_ReturnsConflictStatusWhenEmailExist()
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
                _mapper);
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
        public async Task RegisterUserAccount_ReturnsConflictStatusWhenLoginExist()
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
                _mapper);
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
        public async Task RegisterUserAccount_ReturnsSuccessStatus()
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
                _mapper);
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
        public async Task ConfirmUserEmail_ShouldReturnNotFoundStatusWhenNoDataProvided()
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
                _mapper);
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
        public async Task ConfirmUserEmail_ShouldReturnNotFoundStatusWhenUserNotExistInHeader()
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
                _mapper);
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
        public async Task ConfirmUserEmail_ShouldReturnNotFoundStatusWhenUserNotExistInDto()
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
                _mapper);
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
        public async Task ConfirmUserEmail_ShouldSuccessStatus()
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
                _mapper);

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
                .GetEmailToConfirmAsync(registerForm.Email);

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
        public async Task ConfirmUserEmail_ShouldEmailNotConfirmedStatus()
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
                _mapper);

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
                Code = "000000000"
            };

            var confirmResult = await userAppService
                .ConfirmUserEmailAsync(
                    challangeMail,
                    httpContext);

            //Assert
            confirmResult.Status.Should().Be(Status.EMAIL_NOT_CONFIRMED);
        }
    }
}
