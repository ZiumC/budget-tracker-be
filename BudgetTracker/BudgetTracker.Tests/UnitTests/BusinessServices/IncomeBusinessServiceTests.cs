using AutoMapper;
using BudgetTracker.Infrastructure.MapperProfiles;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Services.BusinessServices;
using FluentAssertions;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Tests.UnitTests.BusinessServices
{
    public class IncomeBusinessServiceTests
    {
        private readonly IMapper _mapper;

        public IncomeBusinessServiceTests()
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
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            var incomeBusinessService = new IncomeBusinessService(
                _mapper,
                incomeDbService);
            Guid incomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SURPLUS);

            //Act
            var result = await incomeBusinessService
                .GetIncomeAsync(incomeGuid);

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
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            var incomeBusinessService = new IncomeBusinessService(
                _mapper,
                incomeDbService);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeBusinessService
                .GetIncomeAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            var incomeBusinessService = new IncomeBusinessService(
                _mapper,
                incomeDbService);
            Guid randomGuid = Guid.NewGuid();
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Wage = 2,
                IsSurplus = true
            };

            //Act
            var result = await incomeBusinessService
                .UpdateIncomeAsync(randomGuid, incomeDto);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdateIncomeAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeDbService = new IncomeDbService(await dbContext);
            var incomeBusinessService = new IncomeBusinessService(
                _mapper,
                incomeDbService);
            Guid surplusIncomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SURPLUS);
            var incomeDto = new PutIncomeDto
            {
                Name = "testrest",
                Wage = 2,
                IsSurplus = true
            };

            //Act
            var result = await incomeBusinessService
                .UpdateIncomeAsync(surplusIncomeGuid, incomeDto);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeBusinessService = new IncomeBusinessService(
                _mapper,
                new IncomeDbService(await dbContext));
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeBusinessService
                .DeleteIncomeAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeBusinessService = new IncomeBusinessService(
                _mapper,
                new IncomeDbService(await dbContext));
            Guid savingIncomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SAVINGS);

            //Act
            var result = await incomeBusinessService
                .DeleteIncomeAsync(savingIncomeGuid);

            //Assert
            result.Should().BeTrue();
        }
    }
}
