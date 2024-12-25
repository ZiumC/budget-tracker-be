using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using BudgetTracker.Services.DatabaseServices.PaymentService;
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
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
                    null,
                    null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(1);
            result?.FirstOrDefault()?.Name.Should().NotBeNullOrEmpty();
            result?.FirstOrDefault()?.Price.Should().Be(180.00m);
            result?.FirstOrDefault()?.Refund.Should().Be(95.00m);
            result?.FirstOrDefault()?.DateUpdated.Should().NotBe(null);
            result?.FirstOrDefault()?.IsPaid.Should().BeFalse();
            result?.FirstOrDefault()?.IdBudget.Should().NotBeEmpty();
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
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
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
                .GetBudgetPaymentsAsync(
                    janBudgetGuid,
                    page,
                    pageSize,
                    null,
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
                .GetBudgetPaymentsAsync(
                    febBudgetGuid,
                    page,
                    pageSize,
                    null,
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
                .GetPaymentAsync(paymentGuid);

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
                .GetPaymentAsync(randomGuid);

            //Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsOrderByDescending()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 15;
            string orderAsc = "DESC";

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentsAsync(
                janBudgetGuid,
                page,
                pageSize,
                null,
                null,
                orderAsc);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
            result?.ElementAt(0).Name.Should().Be("Jedzenie");
            result?.ElementAt(1).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsOrderByAscending()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 15;
            string orderAsc = "Asc";

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentsAsync(
                janBudgetGuid,
                page,
                pageSize,
                null,
                null,
                orderAsc);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
            result?.ElementAt(0).Name.Should().Be("Nelka");
            result?.ElementAt(1).Name.Should().Be("Jedzenie");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsFrom13thOfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 15;
            DateTime from = DateTime.Parse("13/01/2024"); //dd/MM/yyyy

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentsAsync(
                janBudgetGuid,
                page,
                pageSize,
                from,
                null,
                null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.ElementAt(0).Name.Should().Be("Jedzenie");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsTo12thOfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 15;
            DateTime to = DateTime.Parse("12/01/2024"); //dd/MM/yyyy

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentsAsync(
                janBudgetGuid,
                page,
                pageSize,
                null,
                to,
                null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(1);
            result?.ElementAt(0).Name.Should().Be("Nelka");
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsPaymentsBetween12And13OfJan()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid janBudgetGuid = SeedStaticValues.BudgetsGuid.
                GetValueOrDefault(BudgetSeed.Month.JAN);
            int page = 1;
            int pageSize = 15;
            DateTime from = DateTime.Parse("12/01/2024"); //dd/MM/yyyy
            DateTime to = DateTime.Parse("13/01/2024"); //dd/MM/yyyy

            //Act
            var result = await paymentDbService
                .GetBudgetPaymentsAsync(
                janBudgetGuid,
                page,
                pageSize,
                from,
                to,
                null);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result?.Count().Should().Be(2);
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
                .CreateBudgetPaymentAsync(
                    paymentEntity);

            //Assert
            result.Should().NotBeEmpty();
        }

        [Fact]
        public async Task UpdatePaymendAsync_ReturnsSuccessful()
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
                .UpdatPaymentDataAsync(
                paymentGuid,
                paymentEntity);

            //Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdatePaymendAsync_ReturnsFail()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync();
            var paymentDbService = new PaymentDbService(await dbContext);
            Guid paymentGuid = Guid.NewGuid();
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
                .UpdatPaymentDataAsync(
                paymentGuid,
                paymentEntity);

            //Assert
            result.Should().BeFalse();
        }
    }
}
