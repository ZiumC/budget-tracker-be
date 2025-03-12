using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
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
            Guid febBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.FEB);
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
            Guid paymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST);

            //Act
            var result = await paymentDbService
                .GetPaymentEntityAsync(paymentGuid);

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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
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
        public async Task UpdatePaymendAsync_ReturnsSuccess()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid paymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.FIRST);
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
            Guid secondPaymentGuid = SeedStaticValues.PaymentsGuid
                .GetValueOrDefault(PaymentSeed.Row.SECOND);

            //Act
            var paymentEntity = await paymentDbService
                .GetPaymentEntityAsync(secondPaymentGuid);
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
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);

            //Act
            var paymentsCount = await paymentDbService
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
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            DateTime fromDate = DateTime.Parse("13/01/2024");

            //Act
            var paymentsCount = await paymentDbService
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
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
            DateTime toDate = DateTime.Parse("12/01/2024");

            //Act
            var paymentsCount = await paymentDbService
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
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid febBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.FEB);

            //Act
            var paymentsCount = await paymentDbService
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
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
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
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
            plannedPaymentsEntities?.ElementAt(0).Estimated.Should().Be(1451.22m);
            plannedPaymentsEntities?.ElementAt(1).Estimated.Should().Be(901.00m);
            plannedPaymentsEntities?.ElementAt(2).Estimated.Should().Be(312.00m);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAsc()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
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
            plannedPaymentsEntities?.ElementAt(0).Estimated.Should().Be(312.00m);
            plannedPaymentsEntities?.ElementAt(1).Estimated.Should().Be(901.00m);
            plannedPaymentsEntities?.ElementAt(2).Estimated.Should().Be(1451.22m);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentsAsync_ReturnsPlannedPaymentsOrderByEstimatedAscFirstPageOneElement()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN);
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
            plannedPaymentsEntities?.ElementAt(0).Estimated.Should().Be(312.00m);
        }
    }
}
