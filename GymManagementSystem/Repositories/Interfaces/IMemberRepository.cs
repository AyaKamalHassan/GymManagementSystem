using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct=default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcommingMembershipAsync(int id,DateTime now, CancellationToken ct=default);
    }

}
