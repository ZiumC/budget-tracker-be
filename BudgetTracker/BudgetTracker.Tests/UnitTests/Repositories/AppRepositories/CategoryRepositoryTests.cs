using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Repositories.AppRepositories
{
    public class CategoryRepositoryTests
    {
        [Fact]
        public async Task GetCategoryBaseEntityAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await categoryRepository
                .GetCategoryBaseEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetNeedsCategoryEntitiesAsync_ReturnsPaymentCategory()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;

            //Act
            var result = await categoryRepository
                .GetCategoryBaseEntityAsync(categoryGuid);

            //Assert
            result.Should().NotBeNull();
            result!.IsSavings.Should().BeTrue();
            result!.IsWants.Should().BeFalse();
            result!.IsNeeds.Should().BeFalse();
        }

        [Fact]
        public async Task GetNeedsCategoryEntitiesAsync_ReturnsNeedsCategories_WhenOrderByNameAsc()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 1;
            int pageSize = 12;
            string orderBy = "name";
            string order = "asc";

            //Act
            var result = await categoryRepository
                .GetNeedsCategoryEntitiesAsync(
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result!.Count().Should().Be(3);
            result!.ElementAt(0).Id.Should().Be(DbSeed.PaymentCategory.Food);
            result!.ElementAt(0).IsNeeds.Should().BeTrue();
            result!.ElementAt(0).IsWants.Should().BeFalse();
            result!.ElementAt(0).IsSavings.Should().BeFalse();

            result!.ElementAt(1).Id.Should().Be(DbSeed.PaymentCategory.Vet);
            result!.ElementAt(1).IsNeeds.Should().BeTrue();
            result!.ElementAt(1).IsWants.Should().BeFalse();
            result!.ElementAt(1).IsSavings.Should().BeFalse();

            result!.ElementAt(2).Id.Should().Be(DbSeed.PaymentCategory.Health);
            result!.ElementAt(2).IsNeeds.Should().BeTrue();
            result!.ElementAt(2).IsWants.Should().BeFalse();
            result!.ElementAt(2).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetNeedsCategoryEntitiesAsync_ReturnsNeedsCategories_WhenOrderByNameDesc()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 1;
            int pageSize = 12;
            string orderBy = "name";
            string order = "desc";

            //Act
            var result = await categoryRepository
                .GetNeedsCategoryEntitiesAsync(
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result!.Count().Should().Be(3);
            result!.ElementAt(0).Id.Should().Be(DbSeed.PaymentCategory.Health);
            result!.ElementAt(0).IsNeeds.Should().BeTrue();
            result!.ElementAt(0).IsWants.Should().BeFalse();
            result!.ElementAt(0).IsSavings.Should().BeFalse();

            result!.ElementAt(1).Id.Should().Be(DbSeed.PaymentCategory.Vet);
            result!.ElementAt(1).IsNeeds.Should().BeTrue();
            result!.ElementAt(1).IsWants.Should().BeFalse();
            result!.ElementAt(1).IsSavings.Should().BeFalse();

            result!.ElementAt(2).Id.Should().Be(DbSeed.PaymentCategory.Food);
            result!.ElementAt(2).IsNeeds.Should().BeTrue();
            result!.ElementAt(2).IsWants.Should().BeFalse();
            result!.ElementAt(2).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetNeedsCategoryEntitiesAsync_ReturnsNeedsCategories_WhenPageSizeIs1AndOrderByNameAsc()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 2;
            int pageSize = 1;
            string orderBy = "name";
            string order = "asc";

            //Act
            var result = await categoryRepository
                .GetNeedsCategoryEntitiesAsync(
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result!.Count().Should().Be(1);
            result!.ElementAt(0).Id.Should().Be(DbSeed.PaymentCategory.Vet);
            result!.ElementAt(0).IsNeeds.Should().BeTrue();
            result!.ElementAt(0).IsWants.Should().BeFalse();
            result!.ElementAt(0).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetNeedsCategoryEntitiesAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 100;
            int pageSize = 1;

            //Act
            var result = await categoryRepository
                .GetNeedsCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result!.Count().Should().Be(0);
        }

        [Fact]
        public async Task GetNeedsCategoryEntitiesAsync_ReturnsWantsCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 1;
            int pageSize = 100;

            //Act
            var result = await categoryRepository
                .GetWantsCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result!.Count().Should().Be(1);
            result!.ElementAt(0).IsNeeds.Should().BeFalse();
            result!.ElementAt(0).IsWants.Should().BeTrue();
            result!.ElementAt(0).IsSavings.Should().BeFalse();
        }

        [Fact]
        public async Task GetWantsCategoryEntitiesAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 100;
            int pageSize = 1;

            //Act
            var result = await categoryRepository
                .GetWantsCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result!.Count().Should().Be(0);
        }

        [Fact]
        public async Task GetSavingCategoryEntitiesAsync_ReturnsSavingsCategories()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 1;
            int pageSize = 100;

            //Act
            var result = await categoryRepository
                .GetSavingCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result!.Count().Should().Be(1);
            result!.ElementAt(0).IsNeeds.Should().BeFalse();
            result!.ElementAt(0).IsWants.Should().BeFalse();
            result!.ElementAt(0).IsSavings.Should().BeTrue();
        }

        [Fact]
        public async Task GetSavingCategoryEntitiesAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 100;
            int pageSize = 1;

            //Act
            var result = await categoryRepository
                .GetSavingCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result!.Count().Should().Be(0);
        }

        [Fact]
        public async Task CreateCategoryBaseEntityAsync_ReturnsGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            var paymentCategory = new PaymentCategoryModel
            {
                Name = "test",
                Description = "tesyt",
                IsNeeds = false,
                IsWants = true,
                IsSavings = false,
            };

            //Act
            var result = await categoryRepository
                .CreateCategoryBaseEntityAsync(paymentCategory);

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdateCategoryBaseEntityDataAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;
            var paymentCategory = await categoryRepository
                .GetCategoryBaseEntityAsync(categoryGuid);

            //Act
            paymentCategory!.Name = "test";
            var result = await categoryRepository
                .UpdateCategoryBaseEntityDataAsync(paymentCategory!);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentCategoryAsync_ReturnsTrue_WhenPaymentIsNotAssigned()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid categoryGuid = DbSeed.PaymentCategory.Savings;

            //Act
            var paymentCategory = await categoryRepository
                .GetCategoryBaseEntityAsync(categoryGuid);
            var result = await categoryRepository
                .DeletePaymentCategoryAsync(
                    paymentCategory!,
                    [null]);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentCategoryAsync_ReturnsTrue_WhenPaymentIsAssigned()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid categoryGuid = DbSeed.PaymentCategory.Vet;
            Guid paymentGuid = DbSeed.PlannedPayment.Vet;

            //Act
            var paymentCategory = await categoryRepository
                .GetCategoryBaseEntityAsync(categoryGuid);
            var result = await categoryRepository
                .DeletePaymentCategoryAsync(
                    paymentCategory!,
                    [paymentGuid]);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetIncomeCategoryEntitiesAsync_ReturnsIncomeCategoriesDefaultOrder()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await categoryRepository
                .GetIncomeCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNull();
            result!.Count().Should().Be(2);
            result!.ElementAt(0).Id.Should().Be(DbSeed.IncomeCategory.Savings);
            result!.ElementAt(1).Id.Should().Be(DbSeed.IncomeCategory.Paycheck);
        }

        [Fact]
        public async Task GetIncomeCategoryEntitiesAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 100;
            int pageSize = 1;

            //Act
            var result = await categoryRepository
                .GetIncomeCategoryEntitiesAsync(
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
            result!.Count().Should().Be(0);
        }

        [Fact]
        public async Task GetIncomeCategoryEntitiesAsync_ReturnsIncomeCategoriesNameOrderDesc()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            int page = 1;
            int pageSize = 15;
            string orderBy = "name";
            string order = "desc";

            //Act
            var result = await categoryRepository
                .GetIncomeCategoryEntitiesAsync(
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            result.Should().NotBeNull();
            result!.Count().Should().Be(2);
            result!.ElementAt(0).Id.Should().Be(DbSeed.IncomeCategory.Paycheck);
            result!.ElementAt(1).Id.Should().Be(DbSeed.IncomeCategory.Savings);
        }

        [Fact]
        public async Task GetIncomeCategoryEntityAsync_ReturnIncomeCategory()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid guid = DbSeed.IncomeCategory.Paycheck;

            //Act
            var result = await categoryRepository
                .GetIncomeCategoryEntityAsync(guid);

            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetIncomeCategoryEntityAsync_ReturnNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid guid = Guid.NewGuid();

            //Act
            var result = await categoryRepository
                .GetIncomeCategoryEntityAsync(guid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetPaymentCategoryEntityAsync_ReturnsCategoryWithPaymentAssignment()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid guid = DbSeed.PaymentCategory.Food;

            //Act
            var result = await categoryRepository
                .GetPaymentCategoryAssignmentEntitiesAsync(guid);

            //Assert
            result.Should().NotBeNull();
            result.Where(x => x.HasValue).Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task GetPaymentCategoryEntityAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var categoryRepository = new CategoryRepository(dbContext);
            Guid guid = Guid.NewGuid();

            //Act
            var result = await categoryRepository
                .GetPaymentCategoryAssignmentEntitiesAsync(guid);

            //Assert
            result.Should().BeNullOrEmpty();
        }
    }
}
