namespace BudgetTracker.Models.DatabaseModels.AuthorizationDb
{
    public class JwtTokenModel
    {
        public Guid Id { get; set; }
        public required string AccessToken { get; set; }
        public required DateTime TokenExpiriationDate { get; set; }
        public required DateTime DateCreated { get; set; }
    }
}
