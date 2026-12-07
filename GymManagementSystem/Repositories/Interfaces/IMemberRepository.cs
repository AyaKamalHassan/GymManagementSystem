using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct=default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcommingMembershipAsync(int id,DateTime now, CancellationToken ct=default);
        Task<int> AddAsync(Member model,CancellationToken ct =default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression,CancellationToken ct=default);
    
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression,bool tracking=false, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct=default);

        Task<int>DeleteAsync(Member member,CancellationToken ct=default);

    }

}
