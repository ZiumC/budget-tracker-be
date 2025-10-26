using BudgetTracker.Models.DatabaseModels;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITokenAuthService
    {
        public string CreateRefreshToken();
        public string CreateAccessToken(UserModel user);
        public string ValidateTokens();
    }
}
