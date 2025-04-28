namespace BudgetTracker.Models.Dtos
{
    public class AssignmentBaseDto
    {
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class GetAssignmentDto : AssignmentBaseDto
    {
        public GetPaymentCategoryDto Category { get; set; }
    }
}
