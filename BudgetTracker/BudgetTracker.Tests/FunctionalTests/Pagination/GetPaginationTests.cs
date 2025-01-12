using BudgetTracker.Tests.FunctionalTests.Abstractions;
using BudgetTracker.Tests.Utils;
using BudgetTracker.Tests.Utils.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace BudgetTracker.Tests.FunctionalTests.Pagination
{
    public class GetPaginationTests : BaseFunctionalTest
    {
        public GetPaginationTests(FunctionalTestWebAppFactory factory) :
            base(factory)
        {
        }

        [Fact]
        public async Task Should_ReturnOk_WhenPageSizeIsValid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = 12;
            string requestUri = $"{host}/api/Pagination/budgets?" +
                $"pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var pageDto = await response.GetPageDtoAsync();
            pageDto.Should().NotBeNull();
            pageDto?.Pages.Should().BeGreaterThanOrEqualTo(1);
        }

        [Fact]
        public async Task Should_ReturnBadRequest_WhenPageSizeIsInvalid()
        {
            //Arrange
            string host = SeedStaticValues.Host;
            int pageSize = -2;
            string requestUri = $"{host}/api/Pagination/budgets?" +
                $"pageSize={pageSize}";

            //Act
            var response = await HttpClient.GetAsync(requestUri);

            //Assert
            response.Should().NotBeNull();
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var responseProblem = await response.GetProblemDetailsAsync();
            responseProblem.Should().NotBeNull();
            responseProblem?.Title.Should().Be("Bad Request");
            responseProblem?.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
            responseProblem?.Message.Should().Be("Invalid query (pagination)");
        }
    }
}
