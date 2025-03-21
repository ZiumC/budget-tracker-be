using BudgetTracker.Configurations;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class DeleteIncomeTests : IntegrationTestBase
    {
        public DeleteIncomeTests(WebApplicationFactory<Program> factory) : base(factory) { }


        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeGuidNotExist()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"{host}/api/Incomes/{randomGuid}";

            //Act
            var response = await Client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnNoContent_WhenIncomeExist()
        {
            // Arrange
            string host = SeedStaticValues.Host;
            Guid paycheckIncomeGuid = DbSeed.Income.PaycheckGuid;
            string requestUri = $"{host}/api/Incomes/{paycheckIncomeGuid}";

            //Act
            var response = await Client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeGuidIsInvalid()
        {
            // Arrange
            string host = SeedStaticValues.Host;
            string invalidGuid = "dupoaduopapaa";
            ; string requestUri = $"{host}/api/Incomes/{invalidGuid}";

            //Act
            var response = await Client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid guid");
        }

    }
}
