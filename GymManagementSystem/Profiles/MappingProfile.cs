using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>().
             ForMember(des => des.Gender,
             options => options.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                       .ForMember(des => des.Address,
                       options => options.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} -{src.Address.City}"))
                       .ForMember(des => des.DateOfBirth,
                       options => options.MapFrom(src => src.DateOfBirth.ToShortDateString())).
                       ForMember(des => des.PlanName,
                       options => options.MapFrom(src => src.MemberSubscriptions.Select(M => M.Plan.Name).FirstOrDefault())).
                        ForMember(des => des.MembershipStartDate,
                       options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null)).
                          ForMember(des => des.MembershipEndDate,
                       options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null)).
                       ForMember(des => des.MembershipStatus,
                       options => options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));


            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel, Plan>().
            ForMember(des => des.Name, options => options.Ignore());

            CreateMap<CreateMemberViewModel, Member>().
                ForMember(des => des.Address, opt => opt.MapFrom(src => new Address()
                {
                    City = src.City,
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber,
                }));


            CreateMap<Member, UpdateMemberViewModel>().
                ForMember(des => des.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber)).
                ForMember(des => des.Street, opt => opt.MapFrom(src => src.Address.Street)).
                ForMember(des => des.City, opt => opt.MapFrom(src => src.Address.City));
            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    //dest.UpdatedAt = DateTime.UtcNow;
                });


            #region Trainer
            CreateMap<Trainer, TrainerViewModel>();
            CreateMap<CreateTrainerViewModel, Trainer>().
                ForMember(des => des.Address, opt => opt.MapFrom(src => new Address()
                {
                    City = src.City,
                    Street = src.Street,
                    BuildingNumber = src.BuildingNumber,
                }));
            CreateMap<Trainer, TrainerDetailsViewModel>()
                           .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                           .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToShortDateString()));
          
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => DateTime.Now));
            #endregion
        }
    }
}
