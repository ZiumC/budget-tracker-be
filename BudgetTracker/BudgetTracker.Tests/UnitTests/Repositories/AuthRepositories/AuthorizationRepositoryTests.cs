using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Repositories.AuthRepositories
{
    public class AuthorizationRepositoryTests
    {
        [Fact]
        public async Task SaveTokenAsync_SavesToken()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(dbContext);
            var tokenToSave = new BlackListTokenModel
            {
                Type = "Bearer",
                AccessToken = "eyMoCkEdAcCeSsToKeN111=",
                DateCreated = DateTime.Now
            };

            //Act
            var saveResult = await authRepository
                .SaveTokenAsync(tokenToSave);
            var getTokenResult = await authRepository
                .GetBlackListedTokenAsync(tokenToSave.AccessToken);

            //Assert
            saveResult.Should().BeTrue();
            getTokenResult.Should().NotBeNull();
            getTokenResult!.AccessToken.Should().Be(tokenToSave.AccessToken);
        }

        [Fact]
        public async Task UpdateEmailToConfirmAsync_SavesChallangeEmail()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(dbContext);
            var challangeEmailEntity = new ChallangeEmailModel
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login,
                ChallangeCode = "000000000",
                ExpiriationDate = DateTime.Now.AddDays(1)
            };

            //Act
            var saveEmailToConfirmResult = await authRepository
                .SaveEmailToConfirmationAsync(challangeEmailEntity);
            var getChallangeEmailResult = await authRepository
                .GetEmailToConfirmAsync(challangeEmailEntity.Email);

            //Assert
            saveEmailToConfirmResult.Should().BeTrue();
            getChallangeEmailResult.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdateEmailToConfirmAsync_DeletesChallangeEmail()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(dbContext);
            var challangeEmailEntity = new ChallangeEmailModel
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login,
                ChallangeCode = "000000000",
                ExpiriationDate = DateTime.Now.AddDays(1)
            };

            //Act
            var saveEmailToConfirmResult = await authRepository
                .SaveEmailToConfirmationAsync(challangeEmailEntity);
            var deleteChallangeEmailResult = await authRepository
                .DeleteChallangeEmailModelAsync(challangeEmailEntity);
            var getChallangeEmailResult = await authRepository
                .GetEmailToConfirmAsync(challangeEmailEntity.Email);

            //Assert
            saveEmailToConfirmResult.Should().BeTrue();
            deleteChallangeEmailResult.Should().BeTrue();
            getChallangeEmailResult.Should().BeNull();
        }
    }
}
