using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile :Profile
    {

        public MappingProfile()
        {
           CreateMap<Member, MemberViewModel>().
            ForMember(des=>des.Gender,
            options=>options.MapFrom( src=>src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                       .ForMember(des => des.Address,
                       options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} -{src.Address.City}"))
                       .ForMember(des=>des.DateOfBirth,
                       options=>options.MapFrom(src=>src.DateOfBirth.ToShortDateString())).
                       ForMember(des=>des.PlanName,
                       options=>options.MapFrom(src=>src.MemberSubscriptions.Select(M=>M.Plan.Name).FirstOrDefault())).
                        ForMember(des => des.MembershipStartDate,
                       options => options.MapFrom(src => src.MemberSubscriptions.Any()?src.MemberSubscriptions.First().StartDate.ToShortDateString():null)).
                          ForMember(des => des.MembershipEndDate,
                       options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null)).
                       ForMember(des=>des.MembershipStatus,
                       options=>options.MapFrom(src=>src.MemberSubscriptions.Any()?src.MemberSubscriptions.First().Status:null));


            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel, Plan>().
            ForMember(des=>des.Name,options=>options.Ignore()) ;


        }
    }
}
