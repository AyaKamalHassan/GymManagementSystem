using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository 
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository( GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.AnyAsync(condition, ct);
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

        public async Task<int> AddAsync(MemberShip membership, CancellationToken ct = default)
        {
            _dbContext.MemberShips.Add(membership);
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
        public async Task<DateTime?> GetLatestMembershipEndDateForMemberAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
                .Where(m => m.MemberId == memberId && m.EndDate > DateTime.UtcNow)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }

    }
}
