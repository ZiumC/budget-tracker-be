using BudgetTracker.Configurations;
using BudgetTracker.Models.Dtos.User;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BudgetTracker.Tests.FunctionalTests.Income
{
    public class DeleteIncomeTests : IntegrationTestBase
    {
        private readonly HttpClient _client;
        public DeleteIncomeTests(WebApplicationFactory<Program> factory) : base(factory)
        {
            _client = factory.CreateClient();

            string loginUri = "/api/Auth/login";
            var loginRequest = new LoginDto
            {
                EmailOrLogin = DbSeed.User.User1.Login,
                Password = DbSeed.User.User1.Password
            };

            var loginResponse = _client.PostAsJsonAsync(loginUri, loginRequest).Result;
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                loginResponse.GetTokenAsync().Result!.AccessToken);
        }


        [Fact]
        public async Task Should_ReturnNotFound_WhenIncomeGuidNotExist()
        {
            //Arrange
            string randomGuid = Guid.NewGuid().ToString();
            string requestUri = $"/api/Incomes/{randomGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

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
            Guid paycheckIncomeGuid = DbSeed.Income.Paycheck;
            string requestUri = $"/api/Incomes/{paycheckIncomeGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenIncomeGuidIsInvalid()
        {
            // Arrange
            string invalidGuid = "dupoaduopapaa";
            ; string requestUri = $"/api/Incomes/{invalidGuid}";

            //Act
            var response = await _client.DeleteAsync(requestUri);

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
        public async Task Should_ReturnNoContent_WhenIncomeExistAndChecksIfAssignmentAlsoDeleted()
        {
            // Arrange
            Guid paycheckIncomeGuid = DbSeed.Income.Paycheck;
            Guid incomeCategory = DbSeed.IncomeCategory.Paycheck;
            string incomeUri = $"/api/Incomes/{paycheckIncomeGuid}";
            string assignmentUri = $"/api/Incomes/{paycheckIncomeGuid}/assignment";
            string categoriesUri = $"/api/Categories/income" +
                $"?page=1&pageSize=300";

            //Act
            var incomeDeleteReponse = await _client.DeleteAsync(incomeUri);
            var assignmentResponse = await _client.GetAsync(assignmentUri);
            var categoriesResponse = await _client.GetAsync(categoriesUri);

            //Assert
            incomeDeleteReponse.Should().NotBeNull();
            incomeDeleteReponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            assignmentResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
            var responseProblem = await assignmentResponse.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Not Found");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            responseProblem?.Message.Should().BeNullOrEmpty();

            var categories = await categoriesResponse.GetIncomeCategoriesDtoAsync();
            categories!
                .Where(c => c.Id == incomeCategory)
                .Should().NotBeNullOrEmpty();
        }
    }
}
