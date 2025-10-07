using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Statistics
{
    public class GetStatisticsTests : IntegrationTestBase
    {
        public GetStatisticsTests(WebApplicationFactory<Program> factory) : base(factory) { }

        [Fact]
        public async Task Should_ReturnOk_WhenIncomeStatsExists()
        {
            //Arrange 
            Guid guid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Statistics/budget/{guid}/incomes";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            var responseStatistics = await response.GetStatisticsDtoAsync();

            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Wypłata");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(2355m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(123m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Oszczędności");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(2055m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(121.22m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(0m);
        }

        [Fact]
        public async Task Should_ReturnSuccess_WhenIncomeWasAssignedToNotAssignedIncome()
        {
            //Arrange 
            Guid surplusGuid = DbSeed.Income.Surplus;
            string putIncomeUri = $"/api/Incomes/{surplusGuid}";
            var putBody = new PostIncomeDto
            {
                Name = "Nadwyżka",
                Wage = 121.22m,
                Savings = 0,
                IsSurplus = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = "a"
            };

            Guid budgetGuid = DbSeed.Budget.Jan;
            string getStatisticsUri = $"/api/Statistics/budget/{budgetGuid}/incomes";

            //Act 
            var incomeUpdateResponse = await Client.PutAsJsonAsync(putIncomeUri, putBody);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            incomeUpdateResponse.Should().NotBeNull();
            incomeUpdateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();
            responseStatistics?.Keys.Should().HaveCount(2);
            responseStatistics?.Values.Should().HaveCount(2);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Wypłata");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(2355m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(123m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Oszczędności");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(2176.22m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0m);

        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeStatsNotExists()
        {
            //Arrange 
            Guid guid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Statistics/budget/{guid}/incomes";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalidForIncomeStats()
        {
            //Arrange 
            string guid = "AAAAAAAA";
            string requestUri = $"/api/Statistics/budget/{guid}/incomes";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenReguralPaymentStatsExists()
        {
            //Arrange
            Guid guid = DbSeed.Budget.Jan;
            string requestUrl = $"/api/Statistics/budget/{guid}/payments";

            //Act
            var response = await Client.GetAsync(requestUrl);

            //Assert
            response.Should().NotBeNull();
            var paymentStats = await response.GetStatisticsDtoAsync();

            paymentStats?.ElementAt(0).Key.ToString().Should().Be("Not assigned");
            paymentStats?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(285.22m);
            paymentStats?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(56.02m);
            paymentStats?.ElementAt(1).Key.ToString().Should().Be("Jedzenie");
            paymentStats?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(210.00m);
            paymentStats?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0.00m);
            paymentStats?.ElementAt(2).Key.ToString().Should().Be("Weterynarz");
            paymentStats?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(180.00m);
            paymentStats?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(95.00m);
        }

        [Fact]
        public async Task Should_ReturnSuccess_WhenCategoryWasAssignedToNotAssignedReguralPayment()
        {
            //Arrange
            Guid paymentGuid = DbSeed.Payment.Pills;
            string putPaymentUrl = $"/api/Payments/{paymentGuid}";
            var putBody = new PutReguralPaymentDto
            {
                Name = "Leki",
                IsPaid = false,
                Comment = "",
                Price = 285.22m,
                Refund = 56.02m,
                IdPaymentCategory = DbSeed.PaymentCategory.Health,
                AssignmentComment = ""
            };

            Guid budgetGuid = DbSeed.Budget.Jan;
            string getStatisticsUri = $"/api/Statistics/budget/{budgetGuid}/payments";

            //Act
            var paymentUpdateResponse = await Client.PutAsJsonAsync(putPaymentUrl, putBody);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            paymentUpdateResponse.Should().NotBeNull();
            paymentUpdateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Zdrowie");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(285.22m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(56.02m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Jedzenie");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(210.00m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0.00m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(180.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(95.00m);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenReguralPaymentStatsNotFound()
        {
            //Arrange 
            Guid guid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Statistics/budget/{guid}/payments";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalidForReguralPaymentStats()
        {
            //Arrange 
            string guid = "AAAAAAAA";
            string requestUri = $"/api/Statistics/budget/{guid}/payments";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPlannedPaymentStatsExists()
        {
            //Arrange
            Guid guid = DbSeed.Budget.Jan;
            string requestUrl = $"/api/Statistics/budget/{guid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUrl);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            response.Should().NotBeNull();
            var responseStatistics = await response.GetStatisticsDtoAsync();

            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(339.00m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(400.00m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Motoryzacja");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(300.01m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(254.01m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Zdrowie");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(200.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(600.00m);
            responseStatistics?.ElementAt(3).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(3).Value.ElementAt(0).Value.Should().Be(123m);
            responseStatistics?.ElementAt(3).Value.ElementAt(1).Value.Should().Be(123m);
        }

        [Fact]
        public async Task Should_ReturnSuccess_WhenCategoryWasAssignedToNotAssignedPlannedPayment()
        {
            //Arrange
            Guid paymentGuid = DbSeed.PlannedPayment.Electronic;
            string putPaymentUrl = $"/api/Payments/{paymentGuid}/planned";
            var putBody = new PutPlannedPaymentDto
            {
                Name = "Benzyna",
                IsPaid = false,
                Comment = "",
                RealPrice = 123m,
                Estimated = 123m,
                IdPaymentCategory = DbSeed.PaymentCategory.Motorization,
                AssignmentComment = ""
            };

            Guid budgetGuid = DbSeed.Budget.Jan;
            string getStatisticsUri = $"/api/Statistics/budget/{budgetGuid}/payments/planned";

            //Act
            var paymentUpdateResponse = await Client.PutAsJsonAsync(putPaymentUrl, putBody);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            paymentUpdateResponse.Should().NotBeNull();
            paymentUpdateResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(3);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Motoryzacja");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(423.01m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(377.01m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(339.00m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(400.00m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Zdrowie");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(200.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(600.00m);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenPlannedPaymentStatsNotFound()
        {
            //Arrange 
            Guid guid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Statistics/budget/{guid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalidForPlannedPaymentStats()
        {
            //Arrange 
            string guid = "AAAAAAAA";
            string requestUri = $"/api/Statistics/budget/{guid}/payments/planned";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetIncomesNotFoundInRange()
        {
            //Arrange
            string from = "01/10/2030";
            string to = "01/10/2031";
            string requestUri = $"/api/Statistics/incomes" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenRangeIsInvalid()
        {
            //Arrange
            string from = "01/10/2025";
            string to = "99/10/2031";
            string requestUri = $"/api/Statistics/incomes" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (date)");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenCreatedIncomeAndRangeIsValidForTwoBudgets()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string postIncomeUri = $"/api/Budgets/{febGuid}/income";
            var incomeDto = new PostIncomeDto
            {
                Name = "Wyplata",
                IsSurplus = false,
                Wage = 5400.00m,
                Savings = 1900.00m,
                AssignmentComment = "",
                IdIncomeCategory = DbSeed.IncomeCategory.Paycheck
            };

            string from = "01/01/2025";
            string to = "28/02/2025";
            string getStatisticsUri = $"/api/Statistics/incomes" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var postIncomeResponse = await Client.PostAsJsonAsync(postIncomeUri, incomeDto);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(3);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Wypłata");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(7755m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(2023m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Oszczędności");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(2055m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(0m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(121.22m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(0m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenCreatedIncomeAndRangeIsValidForOneBudget()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string postIncomeUri = $"/api/Budgets/{febGuid}/income";
            var incomeDto = new PostIncomeDto
            {
                Name = "Wyplata",
                IsSurplus = false,
                Wage = 5400.00m,
                Savings = 1900.00m,
                AssignmentComment = "",
                IdIncomeCategory = DbSeed.IncomeCategory.Paycheck
            };

            string from = "01/02/2025";
            string to = "28/02/2025";
            string getStatisticsUri = $"/api/Statistics/incomes" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var postIncomeResponse = await Client.PostAsJsonAsync(postIncomeUri, incomeDto);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(1);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Wypłata");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(5400.00m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(1900.00m);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetReguralPaymntsNotFoundInRange()
        {
            //Arrange
            string from = "01/10/2030";
            string to = "01/10/2031";
            string requestUri = $"/api/Statistics/payments" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenCreatedReguralPaymentAndRangeIsValidForTwoBudgets()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string postPaymentUri = $"/api/Budgets/{febGuid}/payment";
            var paymentDto = new PostReguralPaymentDto
            {
                Name = "Wyplata",
                IsPaid = false,
                Price = 230.00m,
                Refund = 0.00m,
                AssignmentComment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Food
            };

            string from = "01/01/2025";
            string to = "28/02/2025";
            string getStatisticsUri = $"/api/Statistics/payments" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var postIncomeResponse = await Client.PostAsJsonAsync(postPaymentUri, paymentDto);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(3);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Jedzenie");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(440.00m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(0.00m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(285.22m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(56.02m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(180.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(95.00m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenCreatedReguralPaymentAndRangeIsValidForOneBudget()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Jan;
            string postPaymentUri = $"/api/Budgets/{febGuid}/payment";
            var paymentDto = new PostReguralPaymentDto
            {
                Name = "Jedzenie biedra",
                IsPaid = false,
                Price = 20.00m,
                Refund = 1.00m,
                AssignmentComment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Food
            };

            string from = "01/01/2025";
            string to = "30/01/2025";
            string getStatisticsUri = $"/api/Statistics/payments" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var postIncomeResponse = await Client.PostAsJsonAsync(postPaymentUri, paymentDto);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(3);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(285.22m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(56.02m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Jedzenie");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(230.00m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(1.00m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(180.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(95.00m);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetPlannedPaymntsNotFoundInRange()
        {
            //Arrange
            string from = "01/10/2030";
            string to = "01/10/2031";
            string requestUri = $"/api/Statistics/payments/planned" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenCreatedPlannedPaymentAndRangeIsValidForTwoBudgets()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string postPaymentUri = $"/api/Budgets/{febGuid}/payments/planned";
            var paymentDto = new PostPlannedPaymentDto
            {
                Name = "Filtr oleju",
                IsPaid = false,
                Estimated = 30.00m,
                RealPrice = 30.00m,
                AssignmentComment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Motorization
            };

            string from = "01/01/2025";
            string to = "28/02/2025";
            string getStatisticsUri = $"/api/Statistics/payments/planned" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var postIncomeResponse = await Client.PostAsJsonAsync(postPaymentUri, paymentDto);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(4);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(339.00m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(400.00m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Motoryzacja");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(330.01m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(284.01m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Zdrowie");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(200.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(600.00m);
            responseStatistics?.ElementAt(3).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(3).Value.ElementAt(0).Value.Should().Be(123m);
            responseStatistics?.ElementAt(3).Value.ElementAt(1).Value.Should().Be(123m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenCreatedPlannedPaymentAndRangeIsValidForOneBudget()
        {
            //Arrange
            Guid janGuid = DbSeed.Budget.Jan;
            string postPaymentUri = $"/api/Budgets/{janGuid}/payments/planned";
            var paymentDto = new PostPlannedPaymentDto
            {
                Name = "Fenistil",
                IsPaid = false,
                Estimated = 20.00m,
                RealPrice = 21.00m,
                AssignmentComment = "",
                IdPaymentCategory = DbSeed.PaymentCategory.Health
            };

            string from = "01/01/2025";
            string to = "30/01/2025";
            string getStatisticsUri = $"/api/Statistics/payments/planned" +
                $"?fromDate={from}&toDate={to}";

            //Act
            var postIncomeResponse = await Client.PostAsJsonAsync(postPaymentUri, paymentDto);
            var statsResponse = await Client.GetAsync(getStatisticsUri);

            //Assert
            statsResponse.Should().NotBeNull();
            var responseStatistics = await statsResponse.GetStatisticsDtoAsync();

            responseStatistics?.Count().Should().Be(4);
            responseStatistics?.ElementAt(0).Key.ToString().Should().Be("Weterynarz");
            responseStatistics?.ElementAt(0).Value.ElementAt(0).Value.Should().Be(339.00m);
            responseStatistics?.ElementAt(0).Value.ElementAt(1).Value.Should().Be(400.00m);
            responseStatistics?.ElementAt(1).Key.ToString().Should().Be("Motoryzacja");
            responseStatistics?.ElementAt(1).Value.ElementAt(0).Value.Should().Be(300.01m);
            responseStatistics?.ElementAt(1).Value.ElementAt(1).Value.Should().Be(254.01m);
            responseStatistics?.ElementAt(2).Key.ToString().Should().Be("Zdrowie");
            responseStatistics?.ElementAt(2).Value.ElementAt(0).Value.Should().Be(221.00m);
            responseStatistics?.ElementAt(2).Value.ElementAt(1).Value.Should().Be(620.00m);
            responseStatistics?.ElementAt(3).Key.ToString().Should().Be("Not assigned");
            responseStatistics?.ElementAt(3).Value.ElementAt(0).Value.Should().Be(123m);
            responseStatistics?.ElementAt(3).Value.ElementAt(1).Value.Should().Be(123m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenSumIsNonZero()
        {
            //Arrange
            Guid guid = DbSeed.Budget.Jan;
            string requestUri = $"/api/Statistics/budget/{guid}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.GetBudgetStatisticsDtoAsync();
            result?.PlannedPayment.Estimated.Should().Be(1377.01m);
            result?.PlannedPayment.RealPrice.Should().Be(962.01m);
            result?.RegularPayment.Price.Should().Be(675.22m);
            result?.RegularPayment.Refund.Should().Be(151.02m);
            result?.Income.Wage.Should().Be(4410m);
            result?.Income.Savings.Should().Be(123.00m);
            result?.Income.BudgetSurplus.Should().Be(0m);
            result?.Income.SavingsSurplus.Should().Be(0m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenIncomesHasBeenAdded()
        {
            //Arrange
            Guid guid = DbSeed.Budget.Feb;
            string getStatisticsUri = $"/api/Statistics/budget/{guid}";
            string postIncomesUri = $"/api/Budgets/{guid}/income";

            var regularIncome = new PostIncomeDto
            {
                Name = "Income with savings",
                IsSurplus = false,
                ForSavings = false,
                Wage = 100,
                Savings = 10,
                IdIncomeCategory = DbSeed.IncomeCategory.Paycheck
            };

            var surplusIncomeForBudget = new PostIncomeDto
            {
                Name = "Surplus income with savings for budget",
                IsSurplus = true,
                ForSavings = false,
                Wage = 100,
                Savings = 10,
                IdIncomeCategory = DbSeed.IncomeCategory.Paycheck
            };

            var surplusIncomeForSavings = new PostIncomeDto
            {
                Name = "Surplus income for savings",
                IsSurplus = true,
                ForSavings = true,
                Savings = 10,
                IdIncomeCategory = DbSeed.IncomeCategory.Paycheck
            };

            //Act
            var regularIncomeRespnse = await Client.PostAsJsonAsync(postIncomesUri, regularIncome);
            var surplusIncomeForBudgetRespnse = await Client.PostAsJsonAsync(postIncomesUri, surplusIncomeForBudget);
            var surplusIncomeForSavingsRespnse = await Client.PostAsJsonAsync(postIncomesUri, surplusIncomeForSavings);
            var statisticsResponse = await Client.GetAsync(getStatisticsUri);


            //Assert
            regularIncomeRespnse.StatusCode.Should().Be(HttpStatusCode.OK);
            surplusIncomeForBudgetRespnse.StatusCode.Should().Be(HttpStatusCode.OK);
            surplusIncomeForSavingsRespnse.StatusCode.Should().Be(HttpStatusCode.OK);
            statisticsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await statisticsResponse.GetBudgetStatisticsDtoAsync();
            result?.Income.Wage.Should().Be(100m);
            result?.Income.Savings.Should().Be(20m);
            result?.Income.BudgetSurplus.Should().Be(100m);
            result?.Income.SavingsSurplus.Should().Be(10m);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetIsEmptyOrNotExist()
        {
            //Arrange
            Guid guid = DbSeed.Budget.Feb;
            string requestUri = $"/api/Statistics/budget/{guid}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenBudgetGuidIsInvalid()
        {
            //Arrange
            string guid = "AAAAAAAA";
            string requestUri = $"/api/Statistics/budget/{guid}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnOk_WhenAddedIncomeWithSavingsInBudget()
        {
            //Arrange
            Guid janGuid = DbSeed.Budget.Jan;
            string incomeRequestUrl = $"/api/Budgets/{janGuid}/income";
            string statisticsRequestUrl = $"/api/Statistics/budget/{janGuid}/categories";
            var postIncomeDto = new PostIncomeDto
            {
                Name = "test",
                Wage = 1332m,
                Savings = 500m,
                IsSurplus = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var postResponse = await Client.PostAsJsonAsync(incomeRequestUrl, postIncomeDto);
            var statsResponse = await Client.GetAsync(statisticsRequestUrl);

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            statsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var statsResult = await statsResponse.GetBudgetCategoryStatsDtoAsync();
            statsResult?.Needs.Should().Be(549.0m);
            statsResult?.Wants.Should().Be(0.0m);
            statsResult?.Savings.Should().Be(623.0m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenAddedPaymentInBudget()
        {
            //Arrange
            Guid janGuid = DbSeed.Budget.Jan;
            string paymentRequestUrl = $"/api/Budgets/{janGuid}/payment";
            string statisticsRequestUrl = $"/api/Statistics/budget/{janGuid}/categories";
            var postPaymentDto = new PostReguralPaymentDto
            {
                Name = "test",
                Price = 420m,
                Refund = 100m,
                IsPaid = true,
                IdPaymentCategory = DbSeed.PaymentCategory.Motorization,
                AssignmentComment = ""
            };

            //Act
            var postResponse = await Client.PostAsJsonAsync(paymentRequestUrl, postPaymentDto);
            var statsResponse = await Client.GetAsync(statisticsRequestUrl);

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            statsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var statsResult = await statsResponse.GetBudgetCategoryStatsDtoAsync();
            statsResult?.Needs.Should().Be(549.0m);
            statsResult?.Wants.Should().Be(320.0m);
            statsResult?.Savings.Should().Be(123.0m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenAddedPaymentTypeOfSavingsInBudget()
        {
            //Arrange
            Guid janGuid = DbSeed.Budget.Jan;
            string paymentRequestUrl = $"/api/Budgets/{janGuid}/payment";
            string statisticsRequestUrl = $"/api/Statistics/budget/{janGuid}/categories";
            var postPaymentDto = new PostReguralPaymentDto
            {
                Name = "test",
                Price = 420m,
                Refund = 120m,
                IsPaid = true,
                IdPaymentCategory = DbSeed.PaymentCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var postResponse = await Client.PostAsJsonAsync(paymentRequestUrl, postPaymentDto);
            var statsResponse = await Client.GetAsync(statisticsRequestUrl);

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            statsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var statsResult = await statsResponse.GetBudgetCategoryStatsDtoAsync();
            statsResult?.Needs.Should().Be(549.0m);
            statsResult?.Wants.Should().Be(0.0m);
            statsResult?.Savings.Should().Be(423.0m);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenGuidIsInvalid()
        {
            //Arrange
            string guid = "AAAAAAAA";
            string requestUri = $"/api/Statistics/budget/{guid}/categories";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WheBudgetIsEmptyOrNotExist()
        {
            //Arrange
            Guid guid = Guid.NewGuid();
            string requestUri = $"/api/Statistics/budget/{guid}/categories";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }

        [Fact]
        public async Task Should_ReturnOk_WhenAddedIncomeWithSavingsInRange()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string fromDate = "01.01.2025";
            string toDate = "01.02.2025";
            string incomeRequestUrl = $"/api/Budgets/{febGuid}/income";
            string statisticsRequestUrl = $"/api/Statistics/categories?" +
                $"fromDate={fromDate}&toDate={toDate}";
            var postIncomeDto = new PostIncomeDto
            {
                Name = "test",
                Wage = 1332m,
                Savings = 500m,
                IsSurplus = true,
                IdIncomeCategory = DbSeed.IncomeCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var postResponse = await Client.PostAsJsonAsync(incomeRequestUrl, postIncomeDto);
            var statsResponse = await Client.GetAsync(statisticsRequestUrl);

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            statsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var statsResult = await statsResponse.GetBudgetCategoryStatsDtoAsync();
            statsResult?.Needs.Should().Be(549.0m);
            statsResult?.Wants.Should().Be(0.0m);
            statsResult?.Savings.Should().Be(623.0m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenAddedPaymentInRange()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string fromDate = "01.01.2025";
            string toDate = "01.02.2025";
            string paymentRequestUrl = $"/api/Budgets/{febGuid}/payment";
            string statisticsRequestUrl = $"/api/Statistics/categories?" +
                $"fromDate={fromDate}&toDate={toDate}";
            var postPaymentDto = new PostReguralPaymentDto
            {
                Name = "test",
                Price = 420m,
                Refund = 100m,
                IsPaid = true,
                IdPaymentCategory = DbSeed.PaymentCategory.Motorization,
                AssignmentComment = ""
            };

            //Act
            var postResponse = await Client.PostAsJsonAsync(paymentRequestUrl, postPaymentDto);
            var statsResponse = await Client.GetAsync(statisticsRequestUrl);

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            statsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var statsResult = await statsResponse.GetBudgetCategoryStatsDtoAsync();
            statsResult?.Needs.Should().Be(549.0m);
            statsResult?.Wants.Should().Be(320.0m);
            statsResult?.Savings.Should().Be(123.0m);
        }

        [Fact]
        public async Task Should_ReturnOk_WhenAddedPaymentTypeOfSavingsInRange()
        {
            //Arrange
            Guid febGuid = DbSeed.Budget.Feb;
            string fromDate = "01.01.2025";
            string toDate = "01.02.2025";
            string paymentRequestUrl = $"/api/Budgets/{febGuid}/payment";
            string statisticsRequestUrl = $"/api/Statistics/categories?" +
                $"fromDate={fromDate}&toDate={toDate}";
            var postPaymentDto = new PostReguralPaymentDto
            {
                Name = "test",
                Price = 420m,
                Refund = 120m,
                IsPaid = true,
                IdPaymentCategory = DbSeed.PaymentCategory.Savings,
                AssignmentComment = ""
            };

            //Act
            var postResponse = await Client.PostAsJsonAsync(paymentRequestUrl, postPaymentDto);
            var statsResponse = await Client.GetAsync(statisticsRequestUrl);

            //Assert
            postResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            statsResponse.StatusCode.Should().Be(HttpStatusCode.OK);

            var statsResult = await statsResponse.GetBudgetCategoryStatsDtoAsync();
            statsResult?.Needs.Should().Be(549.0m);
            statsResult?.Wants.Should().Be(0.0m);
            statsResult?.Savings.Should().Be(423.0m);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenStatsRangeInvalid()
        {
            //Arrange
            string fromDate = "01.02.2025";
            string toDate = "01.01.2025";
            string requestUri = $"/api/Statistics/categories?" +
                $"fromDate={fromDate}&toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (date)");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenToDateIsMissing()
        {
            //Arrange
            string fromDate = "01.02.2025";
            string requestUri = $"/api/Statistics/categories?" +
                $"fromDate={fromDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenFromDateIsMissing()
        {
            //Arrange
            string toDate = "01.02.2025";
            string requestUri = $"/api/Statistics/categories?" +
                $"toDate={toDate}";

            //Act
            var response = await Client.GetAsync(requestUri);

            //Assert
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }
    }
}
