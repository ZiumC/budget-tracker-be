using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos
{
    public class CategoryBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(30, ErrorMessage = "Maximum length is {1}.")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(100, ErrorMessage = "Maximum length is {1}.")]
        public string? Description { get; set; }
    }

    public class PaymentCategoryBase : CategoryBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        public bool IsNeeds { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        public bool IsWants { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        public bool IsSavings { get; set; }
    }

    public class GetPaymentCategoryDto : PaymentCategoryBase
    {
        public Guid Id { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class PostPaymentCategoryDto : PaymentCategoryBase
    {
    }

    public class PutPaymentCategoryDto : PaymentCategoryBase
    {
    }

    public class GetIncomeCategoryDto : CategoryBaseDto
    {
        public Guid Id { get; set; }
        public DateTime DateUpdated { get; set; }
    }

    public class PutIncomeCategoryDto : CategoryBaseDto
    {
    }

    public class PostIncomeCategoryDto : CategoryBaseDto
    {
    }
}
