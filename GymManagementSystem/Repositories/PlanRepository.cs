
using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(
            CancellationToken ct = default)
        {
            return await _dbContext.Plans
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return await _dbContext.Plans
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, ct);
        }
    }
}
