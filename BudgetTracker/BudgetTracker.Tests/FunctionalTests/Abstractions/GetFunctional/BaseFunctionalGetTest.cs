namespace BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional
{
    public class BaseFunctionalGetTest : IClassFixture<FunctionalGetTestWebAppFactory>
    {
        public HttpClient HttpClient { get; init; }

        public BaseFunctionalGetTest(FunctionalGetTestWebAppFactory factory)
        {
            HttpClient = factory.CreateClient();
        }
    }
}
