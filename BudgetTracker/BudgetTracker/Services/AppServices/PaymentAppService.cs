using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class PaymentAppService : IPaymentAppService
    {
        private readonly IMapper _mapper;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICategoryRepository _categoryRepository;

        public PaymentAppService(
            IMapper mapper,
            IPaymentRepository paymentRepository,
            ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _paymentRepository = paymentRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ServiceStatus<GetReguralPaymentDto>> GetRegularPaymentAsync(Guid guid)
        {
            var paymentEntity = await _paymentRepository
                .GetPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return new ServiceStatus<GetReguralPaymentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<GetReguralPaymentDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetReguralPaymentDto?>(paymentEntity)
            };
        }

        public async Task<ServiceStatus<bool>> UpdateRegularPaymentAsync(
            Guid guid,
            PutReguralPaymentDto putPaymentDto)
        {
            var paymentEntity = await _paymentRepository
                .GetPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var mappedDto = _mapper.Map<PutReguralPaymentDto>(putPaymentDto);
            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(mappedDto.IdPaymentCategory);
            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var assignmentEntity = await _categoryRepository
                .GetPaymentAssignmentEntityAsync(paymentEntity.Id);
            if (assignmentEntity != null)
            {
                _mapper.Map(mappedDto, assignmentEntity);
                _mapper.Map(paymentEntity.Id, assignmentEntity);
            }
            else
            {
                var isSuccessfullyCreated = await _paymentRepository
                    .CreatePaymentAssignmentAsync(
                        new PaymentCategoryAssignmentModel
                        {
                            Comment = mappedDto.AssignmentComment,
                            DateUpdated = DateTime.Now,
                            IdPayment = paymentEntity.Id,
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

            _mapper.Map(mappedDto, paymentEntity);

            var isSuccessfullyUpdated = await _paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    assignmentEntity);

            if (!isSuccessfullyUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Result = false,
                    Message = "Repository error, not updated"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> DeletePaymentBaseWithAssignmentAsync(
            Guid guid,
            bool isPlanned)
        {
            PaymentBase? paymentBaseEntity = null;
            if (isPlanned)
            {
                paymentBaseEntity = await _paymentRepository
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentBaseEntity = await _paymentRepository
                    .GetPaymentEntityAsync(guid);
            }

            if (paymentBaseEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var paymentAssignmentEntity = await _categoryRepository
                .GetPaymentAssignmentEntityAsync(guid);

            var isSuccessfullyDeleted = await _paymentRepository
                .DeletePaymentBaseAsync(
                    paymentBaseEntity,
                    paymentAssignmentEntity);

            if (!isSuccessfullyDeleted)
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

        public async Task<ServiceStatus<bool>> PatchPaymentBaseStatusAsync(
            Guid guid,
            PaymentStatusDto paymentStatusDto,
            bool isPlanned)
        {
            PaymentBase? paymentEntity = null;
            if (isPlanned)
            {
                paymentEntity = await _paymentRepository
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentEntity = await _paymentRepository
                    .GetPaymentEntityAsync(guid);
            }

            if (paymentEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            bool isPaidDto = _mapper.Map<bool>(paymentStatusDto);
            if (isPlanned && isPaidDto)
            {
                var plannedPaymentEntity = (PlannedPaymentModel)paymentEntity;
                if (plannedPaymentEntity.RealPrice <= 0)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.VALIDATION_FAILURE,
                        Message = "Paid status can't be true when real price is 0.00 PLN",
                        Result = false
                    };
                }
            }

            _mapper.Map(paymentStatusDto, paymentEntity);

            var isSuccessfullyUpdated = await _paymentRepository
                .UpdatPaymentStatusEntityAsync(
                    paymentEntity);

            if (!isSuccessfullyUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false,
                    Message = "Repository error, not updated"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto putPaymentDto)
        {
            var mappedDto = _mapper.Map<PutPlannedPaymentDto>(putPaymentDto);
            if (mappedDto.IsPaid && mappedDto.RealPrice <= 0)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = "Paid status can't be true when real price is 0.00 PLN",
                    Result = false
                };
            }

            var paymentEntity = await _paymentRepository
                .GetPlannedPaymentEntityAsync(guid);
            if (paymentEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(mappedDto.IdPaymentCategory);
            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var assignmentEntity = await _categoryRepository
                .GetPaymentAssignmentEntityAsync(paymentEntity.Id);
            if (assignmentEntity != null)
            {
                _mapper.Map(putPaymentDto, assignmentEntity);
                _mapper.Map(paymentEntity.Id, assignmentEntity);
                //assignmentEntity.Comment = _mapper.Map<string?>(putPlannedPaymentDto);
                //assignmentEntity.DateUpdated = DateTime.UtcNow;
                //assignmentEntity.IdCategory = categoryEntity.Id;
                //assignmentEntity.IdPayment = plannedPaymentEntity.Id;
            }
            else
            {
                var isSuccessfullyCreated = await _paymentRepository
                    .CreatePaymentAssignmentAsync(
                        new PaymentCategoryAssignmentModel
                        {
                            Comment = mappedDto.AssignmentComment,
                            DateUpdated = DateTime.Now,
                            IdPayment = paymentEntity.Id,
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

            _mapper.Map(mappedDto, paymentEntity);
            //paymentEntity.Name = mappedDto.Name;
            //paymentEntity.Estimated = mappedDto.Estimated;
            //paymentEntity.RealPrice = mappedDto.RealPrice;
            //paymentEntity.IsPaid = mappedDto.IsPaid;
            //paymentEntity.Comment = mappedDto.Comment;
            //paymentEntity.DateUpdated = DateTime.Now;

            var isSuccessfullyUpdated = await _paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    assignmentEntity);

            if (!isSuccessfullyUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Result = false,
                    Message = "Repository error, not updated"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<GetPaymentAssignmentDto>> GetPaymentBaseAssignmentAsync(
            Guid guid,
            bool isPlanned)
        {
            PaymentBase? paymentEntity = null;
            if (isPlanned)
            {
                paymentEntity = await _paymentRepository
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentEntity = await _paymentRepository
                    .GetPaymentEntityAsync(guid);
            }
            if (paymentEntity == null)
            {
                return new ServiceStatus<GetPaymentAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var paymentAssignmentEntity = await _paymentRepository
                .GetPaymentBaseAssignmentAsync(guid);
            if (paymentAssignmentEntity == null)
            {
                return new ServiceStatus<GetPaymentAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(paymentAssignmentEntity.IdCategory);
            if (categoryEntity == null)
            {
                return new ServiceStatus<GetPaymentAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var mappedAssignment = _mapper.Map<GetPaymentAssignmentDto>(paymentAssignmentEntity);
            mappedAssignment.Category = _mapper.Map<GetPaymentCategoryDto>(categoryEntity);

            return new ServiceStatus<GetPaymentAssignmentDto>
            {
                Status = Status.SUCCESS,
                Result = mappedAssignment
            };
        }
    }
}
