using AutoMapper;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;
using System.Globalization;

namespace BudgetTracker.Services.AppServices
{
    public class BudgetAppService : IBudgetAppService
    {
        private readonly IMapper _mapper;
        private readonly IBudgetRepository _budgetRepository;
        private readonly IIncomeRepository _incomeRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICategoryRepository _categoryRepository;

        public BudgetAppService(
            IMapper mapper,
            IBudgetRepository budgetRepository,
            IIncomeRepository incomeRepository,
            IPaymentRepository paymentRepository,
            ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _incomeRepository = incomeRepository;
            _budgetRepository = budgetRepository;
            _paymentRepository = paymentRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ServiceStatus<GetBudgetDto>> GetBudgetAsync(Guid guid)
        {
            var budgetEntity = await _budgetRepository
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return new ServiceStatus<GetBudgetDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<GetBudgetDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetBudgetDto?>(budgetEntity)
            };
        }

        public async Task<ServiceStatus<IEnumerable<GetBudgetDto>>> GetBudgetsAsync(
            int page,
            int pageSize,
            string? fromDate,
            string? toDate,
            string? orderBy,
            string? order)
        {
            DateTime? from = ParameterUtils.ParseDate(fromDate);
            DateTime? to = ParameterUtils.ParseDate(toDate);

            var budgetEntities = await _budgetRepository
                .GetBudgetEntitiesAsync(
                    page,
                    pageSize,
                    from,
                    to,
                    orderBy,
                    order);

            if (budgetEntities == null || budgetEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetBudgetDto>>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<IEnumerable<GetBudgetDto>>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetBudgetDto[]?>(budgetEntities)
            };
        }

        public async Task<ServiceStatus<Guid>> CreateBudgetAsync(
            DateTime budgetDate,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            var firstDayOfMonth = new DateTime(budgetDate.Year, budgetDate.Month, 1);
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            string newBudgetName = budgetDate.ToString("MMMM", CultureInfo.InvariantCulture);

            var budgetsRange = await _budgetRepository
                .GetBudgetEntitiesAsync(
                    firstDayOfMonth,
                    lastDayOfMonth,
                    null,
                    null);

            var existingBudget = budgetsRange?
                .Where(bir => bir.Name == newBudgetName)
                .FirstOrDefault();

            if (existingBudget != null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.CONFLICT,
                    Result = Guid.Empty
                };
            }

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = await _budgetRepository
                    .CreateBudgetEntityAsync(new BudgetModel
                    {
                        Name = newBudgetName,
                        DateStart = firstDayOfMonth,
                        DateEnd = lastDayOfMonth,
                        OwnerId = Guid.Parse(userId)
                    })
            };
        }

        public async Task<ServiceStatus<IEnumerable<GetIncomeDto>>> GetBudgetIncomesAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var budgetIncomeEntities = await _incomeRepository
                .GetBudgetIncomeEntitiesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            if (budgetIncomeEntities == null || budgetIncomeEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetIncomeDto>>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<IEnumerable<GetIncomeDto>>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetIncomeDto[]?>(budgetIncomeEntities)
            };
        }

        public async Task<ServiceStatus<Guid>> CreateBudgetIncomeAsync(
            Guid guid,
            PostIncomeDto postIncomeDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            var budgetEntity = await _budgetRepository
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.NOT_FOUND,
                };
            }

            var mappedIncomeDto = _mapper.Map<PostIncomeDto>(postIncomeDto);
            if (!mappedIncomeDto.IsSurplus)
            {
                if (mappedIncomeDto.Savings > mappedIncomeDto.Wage)
                {
                    return new ServiceStatus<Guid>
                    {
                        Status = Status.VALIDATION_FAILURE,
                    };
                }

                if (mappedIncomeDto.ForSavings)
                {
                    return new ServiceStatus<Guid>
                    {
                        Status = Status.VALIDATION_FAILURE,
                    };
                }
            }

            var incomeCategoryEntity = await _categoryRepository
                .GetIncomeCategoryEntityAsync(mappedIncomeDto.IdIncomeCategory);

            if (incomeCategoryEntity == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.NOT_FOUND,
                    Message = "Income category not found"
                };
            }

            IncomeModel mappedIncomeEntity = _mapper.Map<IncomeModel>(postIncomeDto);
            mappedIncomeEntity.OwnerId = Guid.Parse(userId);
            mappedIncomeEntity.Budget = budgetEntity;

            var createdEntityId = await _incomeRepository
                .CreateBudgetIncomeEntityAsync(
                    mappedIncomeEntity,
                    mappedIncomeDto.IdIncomeCategory,
                    mappedIncomeDto.AssignmentComment);

            if (createdEntityId == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.FAILURE,
                    Message = "Repository error - changes not saved"
                };
            }

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = (Guid)createdEntityId
            };

        }

        public async Task<ServiceStatus<IEnumerable<GetReguralPaymentDto>>> GetBudgetPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var budgetPaymentEntities = await _paymentRepository
                .GetBudgetPaymentEntitiesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);

            if (budgetPaymentEntities == null || budgetPaymentEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetReguralPaymentDto>>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<IEnumerable<GetReguralPaymentDto>>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetReguralPaymentDto[]?>(budgetPaymentEntities)
            };
        }

        public async Task<ServiceStatus<Guid>> CreateBudgetPaymentAsync(
            Guid guid,
            PostReguralPaymentDto postPaymentDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            var budgetEntity = await _budgetRepository
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.NOT_FOUND,
                    Message = "Budget not found"
                };
            }

            Guid idPaymentCategory = _mapper.Map<Guid>(postPaymentDto);
            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(idPaymentCategory);

            if (categoryEntity == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.NOT_FOUND,
                    Message = "Payment category not found"
                };
            }

            RegularPaymentModel mappedPayment = _mapper.Map<RegularPaymentModel>(postPaymentDto);
            mappedPayment.OwnerId = Guid.Parse(userId);
            mappedPayment.Budget = budgetEntity;

            string? assignmentComment = _mapper.Map<string?>(postPaymentDto);

            var createdEntityId = await _paymentRepository
                .CreateBudgetPaymentBaseEntityAsync(
                    mappedPayment,
                    idPaymentCategory,
                    assignmentComment);

            if (createdEntityId == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.FAILURE,
                    Message = "Repository error - changes not saved"
                };
            }

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = (Guid)createdEntityId
            };
        }

        public async Task<ServiceStatus<Guid>> CreateBudgetPlannedPaymentAsync(
            Guid guid,
            PostPlannedPaymentDto newPlannedPaymentDto,
            string? userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.INVALID_PARAMS
                };
            }

            var budgetEntity = await _budgetRepository
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.NOT_FOUND,
                    Message = "Budget not found"
                };
            }

            Guid idPaymentCategory = _mapper.Map<Guid>(newPlannedPaymentDto);
            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(idPaymentCategory);

            if (categoryEntity == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.NOT_FOUND,
                    Message = "Payment category not found"
                };
            }

            PlannedPaymentModel mappedPayment = _mapper.Map<PlannedPaymentModel>(newPlannedPaymentDto);
            mappedPayment.OwnerId = Guid.Parse(userId);
            mappedPayment.Budget = budgetEntity;

            string? assignmentComment = _mapper.Map<string?>(newPlannedPaymentDto);

            var createdEntityId = await _paymentRepository
                .CreateBudgetPaymentBaseEntityAsync(
                    mappedPayment,
                    idPaymentCategory,
                    newPlannedPaymentDto.AssignmentComment);

            if (createdEntityId == null)
            {
                return new ServiceStatus<Guid>
                {
                    Status = Status.FAILURE,
                    Message = "Repository error - changes not saved"
                };
            }

            return new ServiceStatus<Guid>
            {
                Status = Status.SUCCESS,
                Result = (Guid)createdEntityId
            };
        }

        public async Task<ServiceStatus<IEnumerable<GetPlannedPaymentDto>>> GetBudgetPlannedPaymentsAsync(
            Guid guid,
            int page,
            int pageSize,
            string? orderBy,
            string? order)
        {
            var budgetPlannedPaymentEntities = await _paymentRepository
                .GetBudgetPlannedPaymentEntitiesAsync(
                    guid,
                    page,
                    pageSize,
                    orderBy,
                    order);


            if (budgetPlannedPaymentEntities == null ||
                budgetPlannedPaymentEntities.Count() == 0)
            {
                return new ServiceStatus<IEnumerable<GetPlannedPaymentDto>>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<IEnumerable<GetPlannedPaymentDto>>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetPlannedPaymentDto[]?>(budgetPlannedPaymentEntities)
            };
        }

        public async Task<ServiceStatus<bool>> UpdateBudgetAsync(
            Guid guid,
            PutBudgetDto putBudgetDto)
        {
            if (putBudgetDto.DateStart >= putBudgetDto.DateEnd)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Result = false
                };
            }

            var dateStart = _mapper.Map<DateTime?>(
                putBudgetDto,
                c => c.Items["Field"] = "dateStart");

            var dateEnd = _mapper.Map<DateTime?>(
                putBudgetDto,
                c => c.Items["Field"] = "dateEnd");

            if (!dateStart.HasValue || !dateEnd.HasValue)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Result = false
                };
            }

            if (dateStart.Value.Month != dateEnd.Value.Month)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Result = false
                };
            }

            var budgetEntity = await _budgetRepository
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            BudgetModel mappedBudget = _mapper.Map<BudgetModel>(putBudgetDto);
            budgetEntity.DateStart = dateStart.Value;
            budgetEntity.DateEnd = dateStart.Value;
            budgetEntity.Name = putBudgetDto.Name;

            var isSussesfulUpdate = await _budgetRepository
                .UpdateBudgetEntityDataAsync(budgetEntity);

            if (!isSussesfulUpdate)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> DeleteBudgetAsync(Guid guid)
        {
            var budgetEntity = await _budgetRepository
                .GetBudgetEntityAsync(guid);

            if (budgetEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var isSuccessfulDeleted = await _budgetRepository
                .DeleteBudgetEntityAsync(budgetEntity);

            if (!isSuccessfulDeleted)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false,
                    Message = "Repository error"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }
    }
}
