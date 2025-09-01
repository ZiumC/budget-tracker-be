using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.Income;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class IncomeRepositoryTests
    {
        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsOneJanIncome()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(1);
            result?.FirstOrDefault()?.Name.Should().Be("Wypłata");
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsAllJanIncome()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsEmptyJanIncome()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 4;
            int pageSize = 1;

            //Act
            var result = await incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsFebIncome()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            int page = 1;
            int pageSize = 10;

            //Act
            var result = await incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    febBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetIncomeEntityAsync_ReturnIncome()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid surplusIncomeGuid = DbSeed.Income.Surplus;

            //Act
            var result = await incomeRepository
                .GetIncomeEntityAsync(surplusIncomeGuid);

            //Assert
            result.Should().NotBeNull();
            result?.IdBudget.Should().NotBeEmpty();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Wage.Should().Be(121.22m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsSurplus.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeEntityAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await incomeRepository
                .GetIncomeEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsIncomesOrderByDescending()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string order = "DESC";

            //Act
            var result = await incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
            result?.ElementAt(0).Name.Should().Be("Wypłata");
            result?.ElementAt(1).Name.Should().Be("Oszczednosci");
            result?.ElementAt(2).Name.Should().Be("Nadwyżka");
        }

        [Fact]
        public async Task GetBudgetIncomeEntitiesAsync_ReturnsIncomesOrderByAscending()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 12;
            string orderBy = "DateUpdated";
            string order = "ASC";

            //Act
            var result = await incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(3);
            result?.ElementAt(0).Name.Should().Be("Nadwyżka");
            result?.ElementAt(1).Name.Should().Be("Oszczednosci");
            result?.ElementAt(2).Name.Should().Be("Wypłata");
        }

        [Fact]
        public async Task CreateBudgetIncomeAsync_ReturnsCreatedIncomeGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid incomeCategory = DbSeed.IncomeCategory.Savings;
            var incomeEntity = new IncomeModel
            {
                Name = "test",
                DateUpdated = DateTime.Now,
                Wage = 2,
                IsSurplus = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await incomeRepository
                .CreateBudgetIncomeEntityAsync(
                    incomeEntity,
                    incomeCategory,
                    "");

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateOnlyIncomeAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            var incomeEntity = new IncomeModel
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false
            };

            //Act
            var result = await incomeRepository
                .UpdateIncomeEntityDataAsync(
                    incomeEntity,
                    null);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid savingIncomeGuid = DbSeed.Income.Savings;

            //Act
            var incomeEntity = await incomeRepository
                .GetIncomeEntityAsync(savingIncomeGuid);
            var incomeAssignment = await categoryRepository
                .GetIncomeAssignmentEntityAsync(savingIncomeGuid);
            var result = await incomeRepository
                .DeleteIncomeEntityAsync(
                    incomeEntity!,
                    incomeAssignment!);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteIncomeAsync_ReturnsFail()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            var categoryRepository = new CategoryRepository(dbContext);
            Guid savingIncomeGuid = DbSeed.Income.Savings;
            var incomeAssignment = new IncomeCategoryAssignmentModel
            {
                Id = Guid.NewGuid(),
                Comment = "",
                DateUpdated = DateTime.UtcNow,
                IdIncome = Guid.NewGuid(),
                IdCategory = Guid.NewGuid()
            };

            //Act
            var incomeEntity = await incomeRepository
                .GetIncomeEntityAsync(savingIncomeGuid);
            var result = await incomeRepository
                .DeleteIncomeEntityAsync(
                    incomeEntity!,
                    incomeAssignment);

            //Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetIncomesCountAsync(janBudgetGuid, null, null);

            paymentsCount.Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomesFromDateCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime fromDate = DateTime.Parse("10/01/2025");

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetIncomesCountAsync(janBudgetGuid, fromDate, null);

            paymentsCount.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsJanIncomestsToDateCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime toDate = DateTime.Parse("09/01/2025");

            //Act
            var incomesCount = await paginationRepository
                .GetBudgetIncomesCountAsync(janBudgetGuid, null, toDate);

            incomesCount.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetIncomesCountAsync_ReturnsFebIncomesCount()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationRepository = new PaginationRepository(dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;

            //Act
            var paymentsCount = await paginationRepository
                .GetBudgetIncomesCountAsync(febBudgetGuid, null, null);

            paymentsCount.Should().Be(0);
        }

        [Fact]
        public async Task GetIncomeAssignmentEntityAsync_ReturnsIncomeAssignment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid guid = DbSeed.Income.Paycheck;

            //Act
            var incomeAssignmentEntity = await incomeRepository
                .GetIncomeAssignmentEntityAsync(guid);

            //Assert
            incomeAssignmentEntity!.Id.Should().Be(DbSeed.IncomeCategoryAssignment.Paycheck);
            incomeAssignmentEntity!.IdIncome.Should().Be(DbSeed.Income.Paycheck);
            incomeAssignmentEntity!.IdCategory.Should().Be(DbSeed.IncomeCategory.Paycheck);
        }

        [Fact]
        public async Task GetIncomeAssignmentEntityAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid guid = Guid.NewGuid();

            //Act
            var incomeAssignmentEntity = await incomeRepository
                .GetIncomeAssignmentEntityAsync(guid);

            //Assert
            incomeAssignmentEntity.Should().BeNull();
        }

        [Fact]
        public async Task CreateIncomeAssignmentAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            var incomeAssignment = new IncomeCategoryAssignmentModel
            {
                IdCategory = DbSeed.IncomeCategory.Savings,
                IdIncome = DbSeed.Income.Paycheck,
                Comment = "AA",
                DateUpdated = DateTime.UtcNow
            };

            //Act
            var incomeAssignmentEntity = await incomeRepository
                .CreateIncomeAssignmentAsync(incomeAssignment);

            //Assert
            incomeAssignmentEntity.Should().BeTrue();
        }

        [Fact]
        public async Task GetBudgetIncomeWithAssignmentEntitiesAsync_ReturnsIncomesWithAssignments()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var incomeAssignmentEneities = await incomeRepository
                .GetBudgetIncomeWithAssignmentEntitiesAsync(guid);

            //Assert
            incomeAssignmentEneities.Keys.Should().HaveCount(3);
            incomeAssignmentEneities.Values.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetIncomeWithAssignmentEntitiesInRangeAsync_ReturnsEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            DateTime from = DateTime.Parse("01/01/2025");
            DateTime to = DateTime.Parse("01/02/2025");

            //Act
            var incomeAssignmentEneities = await incomeRepository
                .GetIncomeWithAssignmentEntitiesInRangeAsync(from, to);

            //Assert
            incomeAssignmentEneities.Keys.Should().HaveCount(3);
            incomeAssignmentEneities.Values.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetIncomeWithAssignmentEntitiesInRangeAsync_ReturnsEmptyEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            DateTime from = DateTime.Parse("01/02/2025");
            DateTime to = DateTime.Parse("01/04/2025");

            //Act
            var incomeAssignmentEneities = await incomeRepository
                .GetIncomeWithAssignmentEntitiesInRangeAsync(from, to);

            //Assert
            incomeAssignmentEneities.Keys.Should().HaveCount(0);
            incomeAssignmentEneities.Values.Should().HaveCount(0);
        }

        [Fact]
        public async Task GetBudgetIncomesAsync_ShouldReturnIncomeEntities()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await incomeRepository
                .GetBudgetIncomesAsync(guid);

            //Assert
            result.Count().Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task GetIncomesWithSavingsInBudgetAsync_ShouldReturnIncomesInBudget()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await incomeRepository
                .GetIncomesWithSavingsInBudgetAsync(guid);

            //Assert
            result
                .Where(x => x.Savings == 0).ToList().Count()
                .Should().Be(0);
            result.Count().Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task GetIncomesWithSavingsInBudgetAsync_ShouldReturnIncomesInRange()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var incomeRepository = new IncomeRepository(dbContext);
            DateTime fromDate = DateTime.Parse("01.01.2025");
            DateTime toDate = DateTime.Parse("01.02.2025");

            //Act
            var result = await incomeRepository
                .GetIncomesWithSavingsInRangeAsync(
                    fromDate,
                    toDate);

            //Assert
            result
                .Where(x => x.Savings == 0).ToList().Count()
                .Should().Be(0);
            result.Count().Should().BeGreaterThanOrEqualTo(1);
        }
    }
}
