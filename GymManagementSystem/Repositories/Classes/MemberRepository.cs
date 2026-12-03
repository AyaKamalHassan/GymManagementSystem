using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcommingMembershipAsync(int id,DateTime now, CancellationToken ct = default)
        {
         return await   _dbContext.Members.AsNoTracking().Include(m=>m.MemberSubscriptions.Where(ms=>ms.EndDate> now)
            .OrderBy(ms=>ms.StartDate).Take(1)).ThenInclude(ms=>ms.Plan).FirstOrDefaultAsync(ms=>ms.Id==id,ct);

        }
    }
}
