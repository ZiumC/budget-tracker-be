using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ErrorModelCreator _errorResponse;
        private readonly IIncomeDbService _incomedbService;

        public IncomesController(
            IMapper mapper,
            IIncomeDbService icomeDbService)
        {
            _mapper = mapper;
            _incomedbService = icomeDbService;
            _errorResponse = new ErrorModelCreator();
        }

        [HttpGet(ApiRoutes.GuidPath)]
        public async Task<IActionResult> GetIncome(Guid guid)
        {
            var incomeEntity = await _incomedbService.GetIncomeAsync(guid);

            if (incomeEntity == null)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<IncomeDto>(incomeEntity));
        }
    }
}
