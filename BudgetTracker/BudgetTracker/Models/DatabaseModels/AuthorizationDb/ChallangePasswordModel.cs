namespace BudgetTracker.Models.DatabaseModels.AuthorizationDb
{
    public class ChallangePasswordModel
    {
        public Guid Id { get; set; }
        public DateTime ExpiriationDate { get; set; }
        public DateTime LockDate { get; set; }
        public required string Email { get; set; }
        public required string Login { get; set; }
        public required string PasswordSalt { get; set; }
        public required string HashedPassword { get; set; }
        public required string ChallangePassword { get; set; }
    }
}
