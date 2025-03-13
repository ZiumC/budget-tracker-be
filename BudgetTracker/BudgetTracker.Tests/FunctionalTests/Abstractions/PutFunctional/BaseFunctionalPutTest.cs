namespace BudgetTracker.Tests.FunctionalTests.Abstractions.PutFunctional
{
    public class BaseFunctionalPutTest : IClassFixture<FunctionalPutTestWebAppFactory>
    {
        public HttpClient HttpClient { get; init; }

        public BaseFunctionalPutTest(FunctionalPutTestWebAppFactory factory)
        {
            HttpClient = factory.CreateClient();
        }
    }
}
