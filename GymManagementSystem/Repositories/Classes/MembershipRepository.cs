using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository 
    {
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
        }
      

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
                .AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .OrderBy(m => m.StartDate)
                .ToListAsync(ct);
        }

      
        public async Task<DateTime?> GetLatestMembershipEndDateForMemberAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
                .Where(m => m.MemberId == memberId && m.EndDate > DateTime.UtcNow)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }

    }
}
