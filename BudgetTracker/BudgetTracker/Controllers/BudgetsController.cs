using AutoMapper;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ErrorResponse _errorResponse;
        private readonly IConfiguration _config;
        private readonly IBudgetDbService _budgetDbService;

        public BudgetsController(
            IMapper mapper,
            ILogger<BudgetsController> logger,
            IConfiguration config,
            IBudgetDbService budgetDbService)
        {
            _mapper = mapper;
            _config = config;
            _errorResponse = new ErrorResponse();
            _budgetDbService = budgetDbService;
        }

        [HttpGet("{guid}/payments")]
        public async Task<IActionResult> GetBudgetPayments(Guid guid, int page = 1, int pageSize = 15)
        {
            //if (page <= 0 || pageSize <= 0)
            //{
            //    return BadRequest(_errorResponse.Create400ErrorModel(
            //        HttpContext.Request.Path,
            //        _config["Application:ErrorMessages:Query"]
            //        ));
            //}

            var paymentsEntities = await _budgetDbService.GetBudgetPaymentsAsync(guid, page, pageSize);
            if (paymentsEntities == null || paymentsEntities.Count() == 0)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<PaymentDto[]>(paymentsEntities));
        }
    }
}
