using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct = default);
        Task<DateTime?> GetLatestMembershipEndDateForMemberAsync(int memberId, CancellationToken ct = default);

    }
}
