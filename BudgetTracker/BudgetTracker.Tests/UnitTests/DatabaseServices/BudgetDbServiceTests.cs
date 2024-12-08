using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.DatabaseServices
{
    public class BudgetDbServiceTests
    {
        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsOneJanPayment()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync(false);
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid paymentGuid = Dictionaries.BudgetsGuid.
                GetValueOrDefault(Budgets.JAN);
            int page = 1;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    paymentGuid,
                    page,
                    pageSize);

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
                .GetDatabaseContextAsync(false);
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid paymentGuid = Dictionaries.BudgetsGuid.
                GetValueOrDefault(Budgets.JAN);
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    paymentGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyJanPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync(false);
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid paymentGuid = Dictionaries.BudgetsGuid.
                GetValueOrDefault(Budgets.JAN);
            int page = 3;
            int pageSize = 1;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    paymentGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task GetBudgetPaymentsAsync_ReturnsEmptyFebPayments()
        {
            //Arrange
            var dbContext = new InMemoryContext()
                .GetDatabaseContextAsync(false);
            var budgetDbService = new BudgetDbService(await dbContext);
            Guid paymentGuid = Dictionaries.BudgetsGuid.
                GetValueOrDefault(Budgets.FEB);
            int page = 1;
            int pageSize = 15;

            //Act
            var result = await budgetDbService
                .GetBudgetPaymentsAsync(
                    paymentGuid,
                    page,
                    pageSize);

            //Assert
            result.Should().BeNullOrEmpty();
        }

    }
}
