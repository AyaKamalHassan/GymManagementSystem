using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories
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
    }
}
