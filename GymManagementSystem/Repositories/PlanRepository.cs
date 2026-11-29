using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext ;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext= dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct=default)
      => await _dbContext.Plans.AsNoTracking().ToListAsync();
    }
}
