using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class PlannedPaymentProfile : Profile
    {
        public PlannedPaymentProfile()
        {
            CreateMap<PlannedPaymentModel, GetPlannedPaymentDto>();
            CreateMap<PlannedPaymentModel[], GetPlannedPaymentDto[]>();

            CreateMap<PostPlannedPaymentDto, PlannedPaymentModel>();

            CreateMap<PutPlannedPaymentDto, PlannedPaymentModel>();

            CreateMap<PostPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutPlannedPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutPlannedPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
        }
    }
}
