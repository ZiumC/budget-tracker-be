namespace BudgetTracker.Models.Dtos
{
    public class AssignmentBaseDto
    {
        public string? Comment { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class GetPaymentAssignmentDto : AssignmentBaseDto
    {
        public Guid Id { get; set; }
        public GetPaymentCategoryDto Category { get; set; }
    }

    public class GetIncomeAssignmentDto : AssignmentBaseDto
    {
        public Guid Id { get; set; }
        public GetIncomeCategoryDto Category { get; set; }
    }
}
