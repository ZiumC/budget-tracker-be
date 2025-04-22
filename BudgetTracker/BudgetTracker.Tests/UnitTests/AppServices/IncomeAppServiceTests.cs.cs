using AutoMapper;
using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class IncomeAppServiceTests
    {
        private readonly IMapper _mapper;

        public IncomeAppServiceTests()
        {
            if (_mapper == null)
            {
                var mappingConfig = new MapperConfiguration(cfg =>
                {
                    cfg.AddProfile(new IncomeMapperProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                _mapper = mapper;
            }
        }

        [Fact]
        public async Task GetIncomeAsync_ReturnIncome()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;

            //Act
            var result = await incomeAppService
                .GetIncomeAsync(surplusIncomeGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Wage.Should().Be(121.22m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsSurplus.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeAppService
                .GetIncomeAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Wage = 2,
                IsSurplus = true
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(randomGuid, incomeDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext));
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Wage = 2,
                IsSurplus = true
            };

            //Act
            var result = await incomeAppService
                .UpdateIncomeAsync(surplusIncomeGuid, incomeDto);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeAppService
                .DeleteIncomeAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeAppService = new IncomeAppService(
                _mapper,
                new IncomeRepository(dbContext));
            Guid savingIncomeGuid = DbSeed.Income.Savings;

            //Act
            var result = await incomeAppService
                .DeleteIncomeAsync(savingIncomeGuid);

            //Assert
            result.Should().BeTrue();
        }
    }
}
