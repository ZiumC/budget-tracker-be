using BudgetTracker.Configurations.RequestConfig;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Services.DatabaseServices;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ICategoryDbService _categoryDbService;
        private readonly ErrorModelUtils _errorResponse;
        private readonly string[]? _allowedCategoryTpesQuery;

        public CategoriesController(
            IConfiguration config)
        {
            _config = config;
            _errorResponse = new ErrorModelUtils();

            _allowedCategoryTpesQuery = _config
                .GetSection("Application:Request:AllowedCategoryTpesQuery")
                .Get<string[]>();
        }

        [HttpGet(ApiRoutesConfig.Payment)]
        public async Task<IActionResult> GetPaymentCategories(
            [Required] string type,
            string? orderBy,
            string? order,
            int page = 1,
            int pageSize = 15)
        {

            if (!string.IsNullOrEmpty(type) &&
                !_allowedCategoryTpesQuery!.Contains(type, StringComparer.OrdinalIgnoreCase))
            {
                string message = $"{_config["Application:ErrorMessages:Query"]} " +
                    $"(type '{type}' is not allowed)";
                return BadRequest(_errorResponse
                    .Create400ErrorModel(HttpContext.Request.Path, message));
            }

            return Ok();
        }
    }
}
