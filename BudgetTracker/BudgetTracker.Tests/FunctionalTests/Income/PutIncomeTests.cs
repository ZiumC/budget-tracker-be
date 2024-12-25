using BudgetTracker.Models.Dtos;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using BudgetTracker.Tests.Utils;
using System.Net.Http.Json;
using System.Net;
using FluentAssertions;
using BudgetTracker.Tests.Utils.Extensions;
using Microsoft.AspNetCore.Http;

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class PutIncomeTests : BaseFunctionalTest
    {
        public PutIncomeTests(FunctionalTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPayloadAndGuidAreValid() 
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string surplusIncomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SURPLUS)
                .ToString();
            string requestUri = $"{host}/api/Incomes/{surplusIncomeGuid}";
            var paymentDto = new PutIncomeDto
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false
            };

            //Act
            var response = await HttpClient.PutAsJsonAsync(requestUri, paymentDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeGuidNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Incomes/{randomGuid}";
            var incomeDto = new PutIncomeDto
            {
                Name = "aaaaaaaaaa",
                Wage = 133.00m,
                IsSurplus = false
            };

            //Act
            var response = await HttpClient.PutAsJsonAsync(requestUri, incomeDto);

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
        public async Task Should_ReturnUnprocessableEntity_WhenPayloadIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string surplusIncomeGuid = SeedStaticValues.IncomesGuid
                .GetValueOrDefault(IncomeSeed.Type.SURPLUS)
                .ToString();
            string requestUri = $"{host}/api/Payments/{surplusIncomeGuid}";
            var incomeDto = new PutIncomeDto
            {
                Name = "",
                Wage = -133.00m,
                IsSurplus = false
            };

            //Act
            var response = await HttpClient.PutAsJsonAsync(requestUri, incomeDto);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Unprocessable Entity");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
            responseProblem?.Message.Should().Be("Model contains errors");
        }
    }
}
