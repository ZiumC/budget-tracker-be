using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Services.BusinessServices;
using BudgetTracker.Services.DatabaseServices;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IIncomeDbService _incomedbService;
        private readonly IIncomeBusinessService _incomeBusinessService;
        private readonly ErrorModelUtils _errorResponse;

        public IncomesController(
            IMapper mapper,
            IIncomeBusinessService incomeBusinessService,
            IIncomeDbService icomeDbService)
        {
            _mapper = mapper;
            _incomedbService = icomeDbService;
            _incomeBusinessService = incomeBusinessService;
            _errorResponse = new ErrorModelUtils();
        }

        /// <summary>
        /// Returns income by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A income object.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetIncomeDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.GuidPath)]
        public async Task<IActionResult> GetIncome(Guid guid)
        {
            var incomeDto = await _incomeBusinessService.GetIncomeAsync(guid);

            if (incomeDto == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(incomeDto);
        }

        /// <summary>
        /// Updates income by guid
        /// </summary>
        /// <param name="guid">Income unique identifier.</param>
        /// <param name="incomeDto">Income data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutes.GuidPath)]
        public async Task<IActionResult> UpdateIncome(Guid guid, PutIncomeDto incomeDto)
        {
            Income mappedIncome = _mapper.Map<Income>(incomeDto);

            bool isIncomeFound = await _incomedbService
                .UpdateIncomeDataAsync(guid, mappedIncome);


            if (!isIncomeFound)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return NoContent();
        }
    }
}
