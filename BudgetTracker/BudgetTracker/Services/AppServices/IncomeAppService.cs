using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class IncomeAppService : IIncomeAppService
    {
        private readonly IMapper _mapper;
        private readonly IIncomeRepository _incomeRepository;
        private readonly ICategoryRepository _categoryRepository;

        public IncomeAppService(
            IMapper mapper,
            IIncomeRepository incomeRepository,
            ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _incomeRepository = incomeRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ServiceStatus<GetIncomeDto>> GetIncomeAsync(Guid guid)
        {
            var incomeEntity = await _incomeRepository
                .GetIncomeEntityAsync(guid);

            if (incomeEntity == null)
            {
                return new ServiceStatus<GetIncomeDto>
                {
                    Status = Status.NOT_FOUND
                };
            }

            return new ServiceStatus<GetIncomeDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetIncomeDto?>(incomeEntity)
            };
        }

        public async Task<ServiceStatus<bool>> UpdateIncomeAsync(
            Guid guid,
            PutIncomeDto putIncomeDto)
        {
            var incomeEntity = await _incomeRepository
                .GetIncomeEntityAsync(guid);

            if (incomeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var mappedIncomeDto = _mapper.Map<PutIncomeDto>(putIncomeDto);
            if (!mappedIncomeDto.IsSurplus)
            {
                if (mappedIncomeDto.Savings > mappedIncomeDto.Wage)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.VALIDATION_FAILURE,
                        Message = "Savings can't be grater than Wage",
                        Result = false
                    };
                }

                if (mappedIncomeDto.ForSavings)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.VALIDATION_FAILURE,
                        Message = "For savings can't be set",
                        Result = false
                    };
                }
            }

            var categoryEntity = await _categoryRepository
                .GetIncomeCategoryEntityAsync(mappedIncomeDto.IdIncomeCategory);

            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Message = "Income category not found"
                };
            }

            var assignmentEntity = await _incomeRepository
                .GetIncomeAssignmentEntityAsync(incomeEntity.Id);

            string? assignmentComment = mappedIncomeDto.AssignmentComment;

            if (assignmentEntity != null)
            {
                assignmentEntity.Comment = assignmentComment;
                assignmentEntity.DateUpdated = DateTime.UtcNow;
                assignmentEntity.IdIncome = incomeEntity.Id;
                assignmentEntity.IdCategory = categoryEntity.Id;
            }
            else
            {
                var isSuccessfullyCreated = await _incomeRepository
                    .CreateIncomeAssignmentAsync(
                        new IncomeCategoryAssignmentModel
                        {
                            Comment = assignmentComment,
                            DateUpdated = DateTime.UtcNow,
                            IdIncome = incomeEntity.Id,
                            IdCategory = categoryEntity.Id
                        });

                if (!isSuccessfullyCreated)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Result = false,
                        Message = "Repository error, not updated"
                    };
                }

            }

            IncomeModel mappedIncome = _mapper.Map<IncomeModel>(putIncomeDto);

            incomeEntity.Name = mappedIncome.Name;
            incomeEntity.IsSurplus = mappedIncome.IsSurplus;
            incomeEntity.ForSavings = mappedIncome.ForSavings;
            incomeEntity.Wage = mappedIncome.Wage;
            incomeEntity.Savings = mappedIncome.Savings;
            incomeEntity.DateUpdated = DateTime.Now;


            var isSuccessfullyUpdated = await _incomeRepository
                .UpdateIncomeEntityDataAsync(
                    incomeEntity,
                    assignmentEntity);

            if (!isSuccessfullyUpdated)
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

        public async Task<ServiceStatus<bool>> DeleteIncomeWithAssignmentAsync(Guid guid)
        {
            var incomeEntity = await _incomeRepository
                .GetIncomeEntityAsync(guid);

            if (incomeEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var incomeAssignmentEntity = await _categoryRepository
                .GetIncomeAssignmentEntityAsync(guid);

            var isSuccessfullyDeleted = await _incomeRepository
                .DeleteIncomeEntityAsync(
                    incomeEntity,
                    incomeAssignmentEntity);

            if (!isSuccessfullyDeleted)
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

        public async Task<ServiceStatus<GetIncomeAssignmentDto>> GetIncomeCategoryAssignmentAsync(Guid guid)
        {
            IncomeModel? incomeEntity = await _incomeRepository
                .GetIncomeEntityAsync(guid);

            if (incomeEntity == null)
            {
                return new ServiceStatus<GetIncomeAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            IncomeCategoryAssignmentModel? incomeAssignmentEntity = await _incomeRepository
                .GetIncomeAssignmentEntityAsync(guid);

            if (incomeAssignmentEntity == null)
            {
                return new ServiceStatus<GetIncomeAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            IncomeCategoryModel? incomeCategoryEntity = await _categoryRepository
                .GetIncomeCategoryEntityAsync(incomeAssignmentEntity.IdCategory);

            if (incomeCategoryEntity == null)
            {
                return new ServiceStatus<GetIncomeAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var mappedAssignment = _mapper.Map<GetIncomeAssignmentDto>(incomeAssignmentEntity);
            mappedAssignment.Category = _mapper.Map<GetIncomeCategoryDto>(incomeCategoryEntity);

            return new ServiceStatus<GetIncomeAssignmentDto>
            {
                Status = Status.SUCCESS,
                Result = mappedAssignment
            };
        }
    }
}
