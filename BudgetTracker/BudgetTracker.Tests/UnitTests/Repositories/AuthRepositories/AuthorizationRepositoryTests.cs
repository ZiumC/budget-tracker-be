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
        public async Task SaveChallangeEmailAsync_SavesChallangeEmail()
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
                LockDate = DateTime.Now.AddMinutes(1),
                ExpiriationDate = DateTime.Now.AddDays(1)
            };

            //Act
            var saveEmailToConfirmResult = await authRepository
                .SaveChallangeEmailAsync(challangeEmailEntity);
            var getChallangeEmailResult = await authRepository
                .GetChallangeEmailAsync(challangeEmailEntity.Email);

            //Assert
            saveEmailToConfirmResult.Should().BeTrue();
            getChallangeEmailResult.Should().NotBeNull();
        }



        [Fact]
        public async Task SaveChallangeEmailAsync_DeletesChallangeEmail()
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
                LockDate = DateTime.Now.AddMinutes(1),
                ExpiriationDate = DateTime.Now.AddDays(1)
            };

            //Act
            var saveEmailToConfirmResult = await authRepository
                .SaveChallangeEmailAsync(challangeEmailEntity);
            var deleteChallangeEmailResult = await authRepository
                .DeleteChallangeEmailModelAsync(challangeEmailEntity);
            var getChallangeEmailResult = await authRepository
                .GetChallangeEmailAsync(challangeEmailEntity.Email);

            //Assert
            saveEmailToConfirmResult.Should().BeTrue();
            deleteChallangeEmailResult.Should().BeTrue();
            getChallangeEmailResult.Should().BeNull();
        }

        [Fact]
        public async Task UpdateChallangeEmailAsync_UpdatesChallangeEntity()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(dbContext);
            string changedChallangeCode = "100000000";
            var challangeEmailEntity = new ChallangeEmailModel
            {
                Email = DbSeed.User.User7.Email,
                Login = DbSeed.User.User7.Login,
                ChallangeCode = "000000000",
                LockDate = DateTime.Now.AddMinutes(1),
                ExpiriationDate = DateTime.Now.AddDays(1)
            };

            //Act
            var saveResult = await authRepository
                .SaveChallangeEmailAsync(challangeEmailEntity);

            challangeEmailEntity.ChallangeCode = changedChallangeCode;
            var updateResult = await authRepository
                .UpdateChallangeEmailAsync(challangeEmailEntity);

            var getChallangeEntityResult = await authRepository
                .GetChallangeEmailAsync(challangeEmailEntity.Email);

            //Assert
            saveResult.Should().BeTrue();
            updateResult.Should().BeTrue();
            getChallangeEntityResult.Should().NotBeNull();
            getChallangeEntityResult!.ChallangeCode.Should().Be(changedChallangeCode);
        }

        [Fact]
        public async Task SaveChallangePasswordAsync_SavesChallangePassword()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(dbContext);
            var challangeEntity = new ChallangePasswordModel
            {
                Email = "aa@aa.aa",
                Login = "aaaa",
                ExpiriationDate = DateTime.Now.AddDays(1),
                PasswordSalt = "AAAA",
                HashedPassword = "ASADADS",
                ChallangePassword = "aaaa",
            };

            //Act
            var saveResult = await authRepository
                .SaveChallangePasswordAsync(challangeEntity);
            var getChallangePasswordResult = await authRepository
                .GetChallangePasswordAsync(challangeEntity.Email);

            //Assert
            saveResult.Should().BeTrue();
            getChallangePasswordResult.Should().NotBeNull();
            getChallangePasswordResult!.Email.Should().Be(challangeEntity.Email);
        }

        [Fact]
        public async Task SaveChallangePasswordAsync_DeletesChallangeEntity()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetAuthDatabaseContextAsync();
            var authRepository = new AuthorizationRepository(dbContext);
            var challangeEntity = new ChallangePasswordModel
            {
                Email = "aa@aa.aa",
                Login = "aaaa",
                PasswordSalt = "AAAA",
                HashedPassword = "ASADADS",
                ExpiriationDate = DateTime.Now.AddDays(1),
                ChallangePassword = "aaaa",
            };

            //Act
            var saveResult = await authRepository
                .SaveChallangePasswordAsync(challangeEntity);
            var deleteResult = await authRepository
                .DeleteChallangePasswordModelAsync(challangeEntity);
            var getChallangePasswordResult = await authRepository
                .GetChallangePasswordAsync(challangeEntity.Email);

            //Assert
            saveResult.Should().BeTrue();
            deleteResult.Should().BeTrue();
            getChallangePasswordResult.Should().BeNull();

        }
    }
}
