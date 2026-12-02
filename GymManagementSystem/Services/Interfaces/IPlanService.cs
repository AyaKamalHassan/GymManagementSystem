using GymManagementSystem.ViewModels.PlanViewModels;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        //Get All Plans

        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync (CancellationToken ct=default);

        //Get paln to update
        Task<UpdatePlanViewModel?>GetPlanToUpdateAsync(int planId,CancellationToken ct=default);

        //updat plan
        Task<bool>UpdatePlanAsync(int id,UpdatePlanViewModel planViewModel,CancellationToken ct=default);

        // Toggle status
        Task<bool> ToggleStatusAsync (int id,CancellationToken ct=default);
    }
}
