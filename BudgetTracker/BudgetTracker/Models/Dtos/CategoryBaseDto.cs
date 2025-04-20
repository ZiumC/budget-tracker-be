using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos
{
    public class CategoryBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(30, ErrorMessage = "Maximum length is {1}.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(100, ErrorMessage = "Maximum length is {1}.")]
        public string Description { get; set; }
    }

    public class GetPaymentCategoryDto : CategoryBaseDto
    {
        public Guid Id { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsNeeds { get; set; }
        public bool IsWants { get; set; }
        public bool IsSavings { get; set; }
    }
}
