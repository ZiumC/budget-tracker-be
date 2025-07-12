using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.Income;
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
            PutIncomeDto incomeDto)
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

            IncomeModel mappedIncome = _mapper.Map<IncomeModel>(incomeDto);

            incomeEntity.Name = mappedIncome.Name;
            incomeEntity.IsSurplus = mappedIncome.IsSurplus;
            incomeEntity.Wage = mappedIncome.Wage;
            incomeEntity.DateUpdated = DateTime.Now;

            var isSuccessfullyUpdated = await _incomeRepository
                .UpdateIncomeEntityDataAsync(incomeEntity);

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

        public async Task<ServiceStatus<bool>> DeleteIncomeAsync(Guid guid)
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

            var isSuccessfullyDeleted = await _incomeRepository
                .DeleteIncomeEntityAsync(incomeEntity);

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

        //write units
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

            //IncomeCategoryModel? incomeCategoryEntity = await _categoryRepository
            //    .GetIncomeCategoryEntityAsync(incomeAssignmentEntity.IdCategory);

            //if (incomeCategoryEntity == null)
            //{
            //    return new ServiceStatus<GetIncomeAssignmentDto>
            //    {
            //        Status = Status.NOT_FOUND,
            //        Result = null
            //    };
            //}

            var mappedAssignment = _mapper.Map<GetIncomeAssignmentDto>(incomeAssignmentEntity);
            //mappedAssignment.Category = _mapper.Map<GetIncomeCategoryDto>(incomeCategoryEntity);

            return new ServiceStatus<GetIncomeAssignmentDto>
            {
                Status = Status.SUCCESS,
                Result = mappedAssignment
            };
        }
    }
}
