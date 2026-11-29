using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories
{
    public interface IPlanRepository
    {
       Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default);
    }
}
