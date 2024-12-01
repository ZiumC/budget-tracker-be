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
        private readonly ResponseErrorHandler<BudgetsController> _errorHandler;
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
            _errorHandler = new ResponseErrorHandler<BudgetsController>(logger);
            _budgetDbService = budgetDbService;
        }

        [HttpGet("{guid}/payments")]
        public async Task<IActionResult> GetBudgetPayments(string guid, int page = 1, int pageSize = 15)
        {
            Guid parsedGuid;
            bool isGuidCorrect = Guid.TryParse(guid, out parsedGuid);

            if (!isGuidCorrect)
            {
                return UnprocessableEntity(_errorHandler.HandleError(
                    HttpContext,
                    HttpStatusCode.UnprocessableEntity,
                    _config["Application:ErrorMessages:Guid"]));
            }

            if (page <= 0 || pageSize <= 0)
            {
                return UnprocessableEntity(_errorHandler.HandleError(
                    HttpContext,
                    HttpStatusCode.UnprocessableEntity,
                    _config["Application:ErrorMessages:Query"]));
            }

            var paymentsEntities = await _budgetDbService.GetBudgetPaymentsAsync(parsedGuid, page, pageSize);
            if (paymentsEntities == null || paymentsEntities.Count() == 0)
            {
                return NotFound(_errorHandler.HandleError(
                    HttpContext,
                    HttpStatusCode.NotFound));
            }

            return Ok(_mapper.Map<PaymentDto[]>(paymentsEntities));
        }
    }
}
