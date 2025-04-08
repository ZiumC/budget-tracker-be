using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos
{
    public class PaymentsBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        public bool IsPaid { get; set; }

        [MaxLength(512, ErrorMessage = "Maximum length is {1}.")]
        public string? Comment { get; set; }
    }

    public class PaymentBaseDto : PaymentsBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [Range(0.0, Double.MaxValue, ErrorMessage = "Must be greater than {1}.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [Range(0.0, Double.MaxValue, ErrorMessage = "Must be greater than {1}.")]
        public decimal Refund { get; set; }
    }

    public class GetPaymentDto : PaymentBaseDto
    {
        public Guid Id { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class PostPaymentDto : PaymentBaseDto
    {
    }

    public class PutPaymentDto : PaymentBaseDto
    {
    }

    public class PlannedPaymentBaseDto : PaymentsBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [Range(0.0, Double.MaxValue, ErrorMessage = "Must be greater than {1}.")]
        public decimal Estimated { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [Range(0.0, Double.MaxValue, ErrorMessage = "Must be greater than {1}.")]
        public decimal RealPrice { get; set; }
    }

    public class GetPlannedPaymentDto : PlannedPaymentBaseDto
    {
        public Guid Id { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class PostPlannedPaymentDto : PlannedPaymentBaseDto
    {
    }

    public class PutPlannedPaymentDto : PlannedPaymentBaseDto
    {
    }

    public class PaymentStatusDto
    {
        public bool IsPaid { get; set; }
    }
}
