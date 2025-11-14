namespace BudgetTracker.Models.DatabaseModels.AuthorizationDb
{
    public class ChallangeEmailModel
    {
        public Guid Id { get; set; }
        public required DateTime ExpiriationDate { get; set; }
        public required DateTime LockDate { get; set; }
        public required string Login { get; set; }
        public required string Email { get; set; }
        public string? NewEmail { get; set; }
        public required string ChallangeCode { get; set; }
    }
}
