namespace BudgetTracker.Models.Dtos
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal Refund { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsPaid { get; set; }
        public string? Comment { get; set; }
    }
}
