namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class BaseFunctionalTest : IClassFixture<FunctionalTestWebAppFactory>
    {
        public HttpClient HttpClient { get; init; }

        public BaseFunctionalTest(FunctionalTestWebAppFactory factory) 
        {
            HttpClient = factory.CreateClient();
        }
    }
}
