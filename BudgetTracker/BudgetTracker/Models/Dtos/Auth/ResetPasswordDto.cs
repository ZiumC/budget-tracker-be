using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.Auth
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [RegularExpression("^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$|[\\w\\-\\.]+")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$|[\\w\\-\\.]+")]
        public required string Login { get; set; }
    }
}
