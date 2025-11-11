using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetTracker.Infrastructure.EmailTemplates
{
    public class ConfirmEmailModel : PageModel
    {
        public required string Login { get; set; }
        public required string Code { get; set; }
        public required string Expiriation { get; set; }
        public required string? Link { get; set; }
        public void OnGet()
        {
        }
    }
}
