namespace BudgetTracker.Tests.FunctionalTests.Abstractions.PostFunctional
{
    public class BaseFunctionalPostTest : IClassFixture<FunctionalPostTestWebAppFactory>
    {
        public HttpClient HttpClient { get; init; }

        public BaseFunctionalPostTest(FunctionalPostTestWebAppFactory factory)
        {
            HttpClient = factory.CreateClient();
        }
    }
}
