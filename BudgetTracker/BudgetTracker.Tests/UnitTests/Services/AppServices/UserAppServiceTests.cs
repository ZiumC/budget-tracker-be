using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;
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
    }
}
