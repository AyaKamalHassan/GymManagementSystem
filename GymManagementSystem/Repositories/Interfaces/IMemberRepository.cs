using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
        Task<Member?> GetMemberByIdWithCurrentOrUpcommingMembershipAsync(int id,DateTime now, CancellationToken ct=default);

    }

}
