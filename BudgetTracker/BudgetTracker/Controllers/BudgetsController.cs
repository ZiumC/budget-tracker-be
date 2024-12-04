using AutoMapper;
using BudgetTracker.Infrastructure.Utils;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IBudgetDbService _budgetDbService;
        private readonly ErrorResponseUtils _errorResponse;

        public BudgetsController(
            IMapper mapper,
            IConfiguration config,
            IBudgetDbService budgetDbService)
        {
            _mapper = mapper;
            _config = config;
            _budgetDbService = budgetDbService;
            _errorResponse = new ErrorResponseUtils();
        }

        [HttpGet("{guid}/payments")]
        public async Task<IActionResult> GetBudgetPayments(Guid guid, int page = 1, int pageSize = 15)
        {
            var paymentsEntities = await _budgetDbService.GetBudgetPaymentsAsync(guid, page, pageSize);
            if (paymentsEntities == null || paymentsEntities.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<PaymentDto[]>(paymentsEntities));
        }
    }
}
