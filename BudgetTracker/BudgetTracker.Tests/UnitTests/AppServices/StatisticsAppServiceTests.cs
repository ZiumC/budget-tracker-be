using BudgetTracker.Configurations;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Repositories;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.AppServices
{
    public class StatisticsAppServiceTests
    {
        [Fact]
        public async Task GetBudgetIncomeStatisticsAsync_ShouldReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await statisticsAppService
                .GetBudgetIncomeStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Keys.Should().HaveCount(3);
            result.Result?.Values.Should().HaveCount(3);
            result.Result?.ElementAt(0).Key.Should().BeSameAs("Wypłata");
            result.Result?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(2355m);
            result.Result?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(123m);
            result.Result?.ElementAt(1).Key.Should().BeSameAs("Oszczędności");
            result.Result?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(2055m);
            result.Result?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0m);
            result.Result?.ElementAt(2).Key.Should().BeSameAs("Not assigned");
            result.Result?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(121.22m);
            result.Result?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(0m);
        }

        [Fact]
        public async Task GetBudgetIncomeStatisticsAsync_ShouldReturnNotFoundWhenBudgetIncomesNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Feb;

            //Act
            var result = await statisticsAppService
                .GetBudgetIncomeStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetIncomeStatisticsAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = Guid.NewGuid();

            //Act
            var result = await statisticsAppService
                .GetBudgetIncomeStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetReguralPaymentStatisticsAsync_ShouldReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await statisticsAppService
                .GetBudgetReguralPaymentStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Keys.Should().HaveCount(3);
            result.Result?.Values.Should().HaveCount(3);
            result.Result?.ElementAt(1).Key.ToString().Should().Be("Jedzenie");
            result.Result?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(210.00m);
            result.Result?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0.00m);
            result.Result?.ElementAt(2).Key.ToString().Should().Be("Weterynarz");
            result.Result?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(180.00m);
            result.Result?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(95.00m);
            result.Result?.ElementAt(0).Key.ToString().Should().Be("Not assigned");
            result.Result?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(285.22m);
            result.Result?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(56.02m);
        }

        [Fact]
        public async Task GetBudgetReguralPaymentStatisticsAsync_ShouldReturnNotFoundWhenBudgetIncomesNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Feb;

            //Act
            var result = await statisticsAppService
                .GetBudgetReguralPaymentStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetReguralPaymentStatisticsAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = Guid.NewGuid();

            //Act
            var result = await statisticsAppService
                .GetBudgetReguralPaymentStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentStatisticsAsync_ShouldReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await statisticsAppService
                .GetBudgetPlannedPaymentStatisticsAsync(guid);

            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Keys.Should().HaveCount(4);
            result.Result?.Values.Should().HaveCount(4);
            result.Result?.ElementAt(0).Key.ToString().Should().Be("Weterynarz");
            result.Result?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(339.00m);
            result.Result?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(400.00m);
            result.Result?.ElementAt(1).Key.ToString().Should().Be("Motoryzacja");
            result.Result?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(300.01m);
            result.Result?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(254.01m);
            result.Result?.ElementAt(2).Key.ToString().Should().Be("Zdrowie");
            result.Result?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(200.00m);
            result.Result?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(600.00m);
            result.Result?.ElementAt(3).Key.ToString().Should().Be("Not assigned");
            result.Result?.ElementAt(3).Value.ElementAt(0).Value.Should().Be(123m);
            result.Result?.ElementAt(3).Value.ElementAt(1).Value.Should().Be(123m);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentStatisticsAsync_ShouldReturnNotFoundWhenBudgetPlannedPaymentsNotExist()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Feb;

            //Act
            var result = await statisticsAppService
                .GetBudgetPlannedPaymentStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetBudgetPlannedPaymentStatisticsAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = Guid.NewGuid();

            //Act
            var result = await statisticsAppService
                .GetBudgetPlannedPaymentStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetIncomeStatsInRangeAsync_ShouldReturnValidationFailure()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetIncomeStatsInRangeAsync("31/12/2025", "");

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }
        [Fact]
        public async Task GetIncomeStatsInRangeAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetIncomeStatsInRangeAsync("01/12/1999", "01/12/1999");

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetIncomeStatsInRangeAsync_ShouldReturnSucess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetIncomeStatsInRangeAsync("01/01/2025", "01/02/2025");

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().HaveCount(3);
        }

        [Fact]
        public async Task GetReguralPaymentStatsInRangeAsync_ShouldReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetReguralPaymentStatsInRangeAsync("01/01/2025", "01/02/2025");

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result.Should().HaveCount(3);
            result.Result?.ElementAt(0).Key.ToString().Should().Be("Jedzenie");
            result.Result?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(210.00m);
            result.Result?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(0.00m);
            result.Result?.ElementAt(1).Key.ToString().Should().Be("Weterynarz");
            result.Result?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(180.00m);
            result.Result?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(95.00m);
            result.Result?.ElementAt(2).Key.ToString().Should().Be("Not assigned");
            result.Result?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(285.22m);
            result.Result?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(56.02m);
        }

        [Fact]
        public async Task GetReguralPaymentStatsInRangeAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetReguralPaymentStatsInRangeAsync("01/01/1900", "01/11/2020");

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetReguralPaymentStatsInRangeAsync_ShouldReturnValidationFailure()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetReguralPaymentStatsInRangeAsync("01/01/1900", "");

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }

        [Fact]
        public async Task GetPlannedPaymentStatsInRangeAsync_ShouldReturnSuccess()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetPlannedPaymentStatsInRangeAsync("01/01/2025", "01/02/2025");

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Keys.Should().HaveCount(4);
            result.Result?.Values.Should().HaveCount(4);
            result.Result?.ElementAt(0).Key.ToString().Should().Be("Weterynarz");
            result.Result?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(339.00m);
            result.Result?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(400.00m);
            result.Result?.ElementAt(1).Key.ToString().Should().Be("Motoryzacja");
            result.Result?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(300.01m);
            result.Result?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(254.01m);
            result.Result?.ElementAt(2).Key.ToString().Should().Be("Zdrowie");
            result.Result?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(200.00m);
            result.Result?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(600.00m);
            result.Result?.ElementAt(3).Key.ToString().Should().Be("Not assigned");
            result.Result?.ElementAt(3).Value.ElementAt(0).Value.Should().Be(123m);
            result.Result?.ElementAt(3).Value.ElementAt(1).Value.Should().Be(123m);
        }

        [Fact]
        public async Task GetPlannedPaymentStatsInRangeAsync_ShouldReturnNotFound()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetPlannedPaymentStatsInRangeAsync("01/01/1900", "01/11/2020");

            //Assert
            result.Status.Should().Be(Status.NOT_FOUND);
        }

        [Fact]
        public async Task GetPlannedPaymentStatsInRangeAsync_ShouldReturnValidationFailure()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));

            //Act
            var result = await statisticsAppService
                .GetPlannedPaymentStatsInRangeAsync("01/01/1900", "");

            //Assert
            result.Status.Should().Be(Status.VALIDATION_FAILURE);
        }

        [Fact]
        public async Task GetBudgetSumAsync_ShouldReturnSuccessWithNonZeroSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await statisticsAppService
                .GetBudgetSumAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.PlannedPayment.Estimated.Should().Be(1377.01m);
            result.Result?.PlannedPayment.RealPrice.Should().Be(962.01m);
            result.Result?.RegularPayment.Price.Should().Be(675.22m);
            result.Result?.RegularPayment.Refund.Should().Be(151.02m);
            result.Result?.Income.Wage.Should().Be(4531.22m);
            result.Result?.Income.Savings.Should().Be(123.00m);
        }

        [Fact]
        public async Task GetBudgetSumAsync_ShouldReturnSuccessWithZeroSum()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Feb;

            //Act
            var result = await statisticsAppService
                .GetBudgetSumAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.PlannedPayment.Estimated.Should().Be(0.00m);
            result.Result?.PlannedPayment.RealPrice.Should().Be(0.00m);
            result.Result?.RegularPayment.Price.Should().Be(0.00m);
            result.Result?.RegularPayment.Refund.Should().Be(0.00m);
            result.Result?.Income.Wage.Should().Be(0.00m);
            result.Result?.Income.Savings.Should().Be(0.00m);
        }

        [Fact]
        public async Task GetBudgetCategoryStatisticsAsync_ShouldReturnSuccess_WhenIsBudget()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = DbSeed.Budget.Jan;

            //Act
            var result = await statisticsAppService
                .GetBudgetCategoryStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Needs.Should().Be(549.0m);
            result.Result?.Wants.Should().Be(0m);
            result.Result?.Savings.Should().Be(123m);
        }

        [Fact]
        public async Task GetBudgetCategoryStatisticsAsync_ShouldReturnSuccess_WhenIsRandomGuid()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            Guid guid = Guid.NewGuid();

            //Act
            var result = await statisticsAppService
                .GetBudgetCategoryStatisticsAsync(guid);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Needs.Should().Be(0m);
            result.Result?.Wants.Should().Be(0m);
            result.Result?.Savings.Should().Be(0m);
        }

        [Fact]
        public async Task GetBudgetCategoryStatisticsAsync_ShouldReturnSuccess_WhenIsRange()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            string fromDate = "01.01.2025";
            string toDate = "01.02.2025";

            //Act
            var result = await statisticsAppService
                .GetBudgetCategoryStatisticsAsync(
                    fromDate,
                    toDate);

            //Assert
            result.Status.Should().Be(Status.SUCCESS);
            result.Result?.Needs.Should().Be(549.0m);
            result.Result?.Wants.Should().Be(0m);
            result.Result?.Savings.Should().Be(123m);
        }

        [Fact]
        public async Task GetBudgetCategoryStatisticsAsync_ShouldReturnValidationFailure_WhenIsInvalidRange()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetDatabaseContextAsync();
            var statisticsAppService = new StatisticsAppService(
                new IncomeRepository(dbContext),
                new CategoryRepository(dbContext),
                new PaymentRepository(dbContext),
                new BudgetRepository(dbContext));
            string exampleDate = "01.02.2025";

            //Act
            var result1 = await statisticsAppService
                .GetBudgetCategoryStatisticsAsync(
                    "",
                    exampleDate);
            var result2 = await statisticsAppService
                .GetBudgetCategoryStatisticsAsync(
                    exampleDate,
                    "");

            //Assert
            result1.Status.Should().Be(Status.VALIDATION_FAILURE);
            result2.Status.Should().Be(Status.VALIDATION_FAILURE);
        }
    }
}
