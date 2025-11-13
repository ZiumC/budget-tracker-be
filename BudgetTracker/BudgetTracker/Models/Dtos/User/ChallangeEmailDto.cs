using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.User
{
    public class ChallangeEmailDto
    {
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$", ErrorMessage = "Provided email is invalid")]
        public required string Email { get; set; }

        [Required]
        [MinLength(9, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(9, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Provided code is invalid")]
        public required string Code { get; set; }
    }
}
