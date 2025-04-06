using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid febBudgetGuid = DbSeed.Budget.FebGuid;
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
            Guid dogPaymentGuid = DbSeed.Payment.DogGuid;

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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
            var paymentEntity = new Payment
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
                .CreateBudgetPaymentEntityAsync(
                    paymentEntity);

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdatePaymentAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogGuid;
            var paymentEntity = new Payment
            {
                Name = "aaaaaa",
                Price = 2m,
                Refund = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
            };

            //Act
            var result = await paymentDbService
                .UpdatPaymentEntityDataAsync(paymentEntity);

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
            Guid foodPaymentGuid = DbSeed.Payment.FoodGuid;

            //Act
            var paymentEntity = await paymentDbService
                .GetPaymentEntityAsync(foodPaymentGuid);
            var result = await paymentDbService
                .DeletePaymentEntity(paymentEntity);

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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;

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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid febBudgetGuid = DbSeed.Budget.FebGuid;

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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
                .Id.Should().Be(DbSeed.PlannedPayment.HealtGuid);
            plannedPaymentsEntities?.ElementAt(1)
                .Id.Should().Be(DbSeed.PlannedPayment.VetGuid);
            plannedPaymentsEntities?.ElementAt(2)
                .Id.Should().Be(DbSeed.PlannedPayment.MotobikeGuid);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAsc()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
                .Id.Should().Be(DbSeed.PlannedPayment.MotobikeGuid);
            plannedPaymentsEntities?.ElementAt(1)
                .Id.Should().Be(DbSeed.PlannedPayment.VetGuid);
            plannedPaymentsEntities?.ElementAt(2)
                .Id.Should().Be(DbSeed.PlannedPayment.HealtGuid);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAscFirstPageOneElement()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = DbSeed.Budget.JanGuid;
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
                .Id.Should().Be(DbSeed.PlannedPayment.MotobikeGuid);
        }

        [Fact]
        public async Task CreatePlannedPaymentEntityAsync_ReturnsEntityGuid()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            var plannedPaymentData = new PlannedPayment
            {
                Name = "Test",
                Estimated = 120m,
                RealPrice = 200m,
                IsPaid = true,
                Comment = null
            };

            //Act
            var result = await paymentDbService
                .CreateBudgetPlannedPaymentEntityAsync(plannedPaymentData);

            //Assert
            result.Should().NotBeEmpty();
        }


        [Fact]
        public async Task DeletePlannedPayment_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid vetPlannedPaymentGuid = DbSeed.PlannedPayment.VetGuid;

            //Act
            var plannedPaymentEntity = await paymentDbService
                .GetPlannedPaymentEntityAsync(vetPlannedPaymentGuid);
            var result = await paymentDbService
                .DeletePlannedPaymentEntity(plannedPaymentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatPlannedPaymentAsync_ReturnsTrue()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid dogPaymentGuid = DbSeed.Payment.DogGuid;
            var paymentEntity = new PlannedPayment
            {
                Name = "aaaaaa",
                Estimated = 2m,
                RealPrice = 0m,
                DateUpdated = DateTime.Now,
                IsPaid = false,
            };

            //Act
            var result = await paymentDbService
                .UpdatPlannedPaymentEntityDataAsync(paymentEntity);

            //Assert
            result.Should().BeTrue();
        }
    }
}
