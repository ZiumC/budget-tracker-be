using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions.PostFunctional;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using BudgetTracker.Tests.Utils.Seed;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Payment
{
    public class PostPaymentTests : BaseFunctionalPostTest
    {
        public PostPaymentTests(FunctionalPostTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPayloadAndGuidAreValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payment";
            var incomeDto = new PostPaymentDto
            {
                Name = "testtest",
                Price = 133.00m,
                Refund = 60.00m,
                IsPaid = false,
                Comment = "AAAAAAAAAAAAAAA"
            };

            //Act
            var response = await HttpClient.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var returnedGuid = await response.GetReturnedGuidDtoAsync();
            returnedGuid.Should().NotBeNull();
            returnedGuid?.Id.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string janBudgetGuid = SeedStaticValues.BudgetsGuid
                .GetValueOrDefault(BudgetSeed.Month.JAN)
                .ToString();
            string requestUri = $"{host}/api/Budgets/{janBudgetGuid}/payment";
            var incomeDto = new PostPaymentDto
            {
                Name = "",
                Price = 133.00m,
                Refund = -20.00m,
                IsPaid = false
            };

            //Act
            var response = await HttpClient.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenBudgetNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Budgets/{randomGuid}/payment";
            var incomeDto = new PostIncomeDto
            {
                Name = "testtest",
                Wage = 2m,
                IsSurplus = false
            };

            //Act
            var response = await HttpClient.PostAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();
        }
    }
}
