using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {

        public MemberRepository(GymDbContext dbContext):base(dbContext) 
        {
        }

        
        public async Task<Member?> GetMemberByIdWithCurrentOrUpcommingMembershipAsync(int id,DateTime now, CancellationToken ct = default)
        {
         return await   _dbContext.Members.AsNoTracking().Include(m=>m.MemberSubscriptions.Where(ms=>ms.EndDate> now)
            .OrderBy(ms=>ms.StartDate).Take(1)).ThenInclude(ms=>ms.Plan).FirstOrDefaultAsync(ms=>ms.Id==id,ct);

        }

      
        }     
    }
