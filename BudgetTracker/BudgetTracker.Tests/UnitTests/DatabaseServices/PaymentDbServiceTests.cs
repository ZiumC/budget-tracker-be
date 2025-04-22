using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class PaymentDbServiceTests
    {
        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsOneJanPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(1);
            result?.FirstOrDefault()?.Name.Should().Be("Jedzenie");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsAllJanPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyJanPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 3;
            int pageSize = 1;

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyFebPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                    febBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnsPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;

            //Act
            var result = await paymentDbService
                .GetPaymentEntityAsync(dogPaymentGuid);

            //Assert
            result.Should().NotBeNull();
            result?.Name.Should().NotBeNullOrEmpty();
            result?.Price.Should().Be(180.00m);
            result?.Refund.Should().Be(95.00m);
            result?.DateUpdated.Should().NotBe(null);
            result?.IsPaid.Should().BeFalse();
            result?.IdBudget.Should().NotBeEmpty();
        }

        [Fact]
        public async Task GetPaymentAsync_ReturnsNull()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid randomGuid = Guid.NewGuid();

            //Act
            var result = await paymentDbService
                .GetPaymentEntityAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsOrderByPrice()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "price";

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                janBudgetGuid,
                page,
                pageSize,
                orderBy,
                null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
            result?.ElementAt(0).Name.Should().Be("Jedzenie");
            result?.ElementAt(1).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsOrderByRefundAsc()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "refund";
            string order = "Asc";

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentEntitiesAsync(
                janBudgetGuid,
                page,
                pageSize,
                orderBy,
                order);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
            result?.ElementAt(0).Name.Should().Be("Jedzenie");
            result?.ElementAt(1).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsCreatedPaymentGuid()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid categoryGuid = DbSeed.PaymentCategory.Food;
            var paymentEntity = new PaymentModel
            {
                Name = "test",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentDbService
                .CreateBudgetPaymentBaseEntityAsync(
                    paymentEntity,
                    categoryGuid,
                    "");

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateBudgetPaymentAsync_ReturnsNull_WhenIdCategoryNotFound()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid randomCategoryGuid = Guid.NewGuid();
            var paymentEntity = new PaymentModel
            {
                Name = "test",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentDbService
                .CreateBudgetPaymentBaseEntityAsync(
                    paymentEntity,
                    randomCategoryGuid,
                    "");

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenOnlyPaymentData()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            var paymentEntity = new PaymentModel
            {
                Name = "aaaaaa",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdCategoryAssignment = categoryAssignmentGuid
            };
            var paymentAssignmentEntity = await categoryDbService
                .GetPaymentAssignmentEntityAsync(categoryAssignmentGuid);

            //Act
            var result = await paymentDbService
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenOnlyPaymentAssignmentData()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categorySavingsGuid = DbSeed.PaymentCategory.Savings;
            var paymentEntity = await paymentDbService
                .GetPaymentEntityAsync(dogPaymentGuid);
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdPaymentCategory = categorySavingsGuid
            };

            //Act
            var result = await paymentDbService
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity!,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess_WhenFullPaymentData()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogsFood;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categorySavingsGuid = DbSeed.PaymentCategory.Savings;
            var paymentEntity = new PaymentModel
            {
                Name = "aaaaaa",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdCategoryAssignment = DbSeed.PaymentCategoryAssignment.DogsFood
            };
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdPaymentCategory = categorySavingsGuid
            };

            //Act
            var result = await paymentDbService
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePaymentAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            Guid foodPaymentGuid = DbSeed.Payment.Food;

            //Act
            var paymentEntity = await paymentDbService
                .GetPaymentEntityAsync(foodPaymentGuid);
            var paymentAssignmentEntity = await categoryDbService
                .GetPaymentAssignmentEntityAsync(paymentEntity!.IdCategoryAssignment);
            var result = await paymentDbService
                .DeletePaymentBaseAsync(paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsJanPaymentsCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;

            //Act
            var paymentsCount = await paginationDbService
                .GetBudgetPaymentsCountAsync(janBudgetGuid, null, null);

            //Assert
            paymentsCount.Should().Be(2);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsJanPaymentsFromDateCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime fromDate = DateTime.Parse("13/01/2025");

            //Act
            var paymentsCount = await paginationDbService
                .GetBudgetPaymentsCountAsync(janBudgetGuid, fromDate, null);

            //Assert
            paymentsCount.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsJanPaymentsToDateCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            DateTime toDate = DateTime.Parse("12/01/2025");

            //Act
            var paymentsCount = await paginationDbService
                .GetBudgetPaymentsCountAsync(janBudgetGuid, null, toDate);

            //Assert
            paymentsCount.Should().Be(1);
        }

        [Fact]
        public async Task GetBudgetPaymentsCountAsync_ReturnsFebPaymentsCount()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paginationDbService = new PaginationDbService(await dbContext);
            Guid febBudgetGuid = DbSeed.Budget.Feb;

            //Act
            var paymentsCount = await paginationDbService
                .GetBudgetPaymentsCountAsync(febBudgetGuid, null, null);

            //Assert
            paymentsCount.Should().Be(0);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsJanPlannedPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;

            //Act
            var plannedPaymentsEntities = await paymentDbService
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(3);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimated()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "estimated";

            //Act
            var plannedPaymentsEntities = await paymentDbService
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    null);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(3);
            plannedPaymentsEntities?.ElementAt(0)
                .Id.Should().Be(DbSeed.PlannedPayment.Health);
            plannedPaymentsEntities?.ElementAt(1)
                .Id.Should().Be(DbSeed.PlannedPayment.Vet);
            plannedPaymentsEntities?.ElementAt(2)
                .Id.Should().Be(DbSeed.PlannedPayment.Motobike);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAsc()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 15;
            string orderBy = "estimated";
            string order = "asc";

            //Act
            var plannedPaymentsEntities = await paymentDbService
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(3);
            plannedPaymentsEntities?.ElementAt(0)
                .Id.Should().Be(DbSeed.PlannedPayment.Motobike);
            plannedPaymentsEntities?.ElementAt(1)
                .Id.Should().Be(DbSeed.PlannedPayment.Vet);
            plannedPaymentsEntities?.ElementAt(2)
                .Id.Should().Be(DbSeed.PlannedPayment.Health);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAscFirstPageOneElement()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            int page = 1;
            int pageSize = 1;
            string orderBy = "estimated";
            string order = "asc";

            //Act
            var plannedPaymentsEntities = await paymentDbService
                .GetBudgetPlannedPaymentEntitiesAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            //Assert
            plannedPaymentsEntities?.Count().Should().Be(1);
            plannedPaymentsEntities?.ElementAt(0)
                .Id.Should().Be(DbSeed.PlannedPayment.Motobike);
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentAsync_ReturnsCreatedPaymentGuid()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid categoryGuid = DbSeed.PaymentCategory.Food;
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentDbService
                .CreateBudgetPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    categoryGuid,
                    "");

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task CreateBudgetPlannedPaymentAsync_ReturnsNull_WhenIdCategoryNotFound()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.Jan;
            Guid randomCategoryGuid = Guid.NewGuid();
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = false,
                IdBudget = janBudgetGuid
            };

            //Act
            var result = await paymentDbService
                .CreateBudgetPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    randomCategoryGuid,
                    "");

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccess_WhenOnlyPaymentData()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            Guid motobikePaymentGuid = DbSeed.PlannedPayment.Motobike;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.Motorization;
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = true,
                IdCategoryAssignment = categoryAssignmentGuid
            };
            var paymentAssignmentEntity = await categoryDbService
                .GetPaymentAssignmentEntityAsync(categoryAssignmentGuid);

            //Act
            var result = await paymentDbService
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccess_WhenOnlyPaymentAssignmentData()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid motobikePaymentGuid = DbSeed.PlannedPayment.Motobike;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categoryMotorizationGuid = DbSeed.PaymentCategory.Motorization;
            var plannedPaymentEntity = await paymentDbService
                .GetPlannedPaymentEntityAsync(motobikePaymentGuid);
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdPaymentCategory = categoryMotorizationGuid
            };

            //Act
            var result = await paymentDbService
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity!,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePlannedPaymentAsync_ReturnsSuccess_WhenFullPaymentData()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid motobikePaymentGuid = DbSeed.PlannedPayment.Motobike;
            Guid categoryAssignmentGuid = DbSeed.PaymentCategoryAssignment.DogsFood;
            Guid categoryMotorizationGuid = DbSeed.PaymentCategory.Motorization;
            var plannedPaymentEntity = new PlannedPayment
            {
                Name = "test",
                Estimated = 212m,
                RealPrice = 0,
                DateUpdated = DateTime.Now,
                IsPaid = true,
                IdCategoryAssignment = categoryAssignmentGuid
            };
            var paymentCategoryEntity = new PaymentCategoryAssignmentModel
            {
                Id = categoryAssignmentGuid,
                Comment = "AAAAAAA",
                DateUpdated = DateTime.Now,
                IdPaymentCategory = categoryMotorizationGuid
            };

            //Act
            var result = await paymentDbService
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    paymentCategoryEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeletePlannedPaymentAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var categoryDbService = new CategoryDbService(await dbContext);
            Guid vetPaymentGuid = DbSeed.PlannedPayment.Motobike;

            //Act
            var plannedPaymentEntity = await paymentDbService
                .GetPlannedPaymentEntityAsync(vetPaymentGuid);
            var paymentAssignmentEntity = await categoryDbService
                .GetPaymentAssignmentEntityAsync(plannedPaymentEntity!.IdCategoryAssignment);
            var result = await paymentDbService
                .DeletePaymentBaseAsync(paymentAssignmentEntity);

            //Assert
            result.Should().BeTrue();
        }
    }
}
