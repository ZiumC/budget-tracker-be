using AutoMapper;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles
{
    public class PlannedPaymentMapperProfile : Profile
    {
        public PlannedPaymentMapperProfile()
        {
            CreateMap<PlannedPayment, GetPlannedPaymentDto>();
            CreateMap<PlannedPayment[], GetPlannedPaymentDto[]>();
            CreateMap<PostPlannedPaymentDto, PlannedPayment>();
            CreateMap<PutPlannedPaymentDto, PlannedPayment>();
        }
    }
}
