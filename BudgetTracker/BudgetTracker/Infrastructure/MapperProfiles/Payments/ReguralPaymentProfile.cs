using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class ReguralPaymentProfile : Profile
    {
        public ReguralPaymentProfile()
        {
            CreateMap<RegularPaymentModel, GetReguralPaymentDto>();
            CreateMap<RegularPaymentModel[], GetReguralPaymentDto[]>();

            CreateMap<PostReguralPaymentDto, RegularPaymentModel>();

            CreateMap<PutReguralPaymentDto, RegularPaymentModel>();

            CreateMap<PostReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
        }
    }
}
