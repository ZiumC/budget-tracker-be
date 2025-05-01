namespace BudgetTracker.Models.Dtos
{
    public class AssignmentBaseDto
    {
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class GetAssignmentDto : AssignmentBaseDto
    {
        public Guid Id { get; set; }
        public GetPaymentCategoryDto Category { get; set; }
    }
}
