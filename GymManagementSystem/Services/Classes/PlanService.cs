using AutoMapper;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository ,IMembershipRepository membershipRepository,IMapper mapper)
        {
           _planRepository = planRepository;
           _membershipRepository = membershipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetAllPlansAsync();

            var PlansViewModel =_mapper.Map<IEnumerable<PlanViewModel>>(Plans);
            //    Plans.Select(p => new PlanViewModel()
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Price = p.Price,
            //    DurationDays = p.DurationDays,
            //    Description = p.Description,
            //    IsActive = p.IsActive
            //});

            return PlansViewModel;
        }

      

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan == null)
            {

                return null;
            }

            if (!plan.IsActive)
            {
                return null;

            }

            var hasActiveMembership = await HasActiveMembershipAsync(planId, ct) ;
            if (hasActiveMembership)
            {
                return null;
            }
            var planViewModel= _mapper.Map<UpdatePlanViewModel>(plan);
                

                
            //    new UpdatePlanViewModel()
            //{
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    Price = plan.Price,
            //    DurationDays = plan.DurationDays

            //};
            return planViewModel;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan =await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null)
                return false;
            //Active & ActiveMemberShip XXXXXX
            //Active & no ActiveMemberShip Toggle
            if(plan.IsActive && await HasActiveMembershipAsync(id,ct))
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt= DateTime.UtcNow;
           return await _planRepository.UpdateAsync(ct)>0;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            var HasActiveMembership = await HasActiveMembershipAsync(id, ct);
            if (HasActiveMembership)
            {
                return false;

            }
            _mapper.Map(UpdatedPlan, plan);

            //plan.Price = UpdatedPlan.Price;
            //plan.Description = UpdatedPlan.Description;
            //plan.DurationDays = UpdatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;


            return await _planRepository.UpdateAsync(ct) > 0;

        }

        private Task<bool> HasActiveMembershipAsync(int id, CancellationToken ct)
        {
            return _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
        }
    }
}
