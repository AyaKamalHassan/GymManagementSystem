using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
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
            return await _dbContext.Plans .FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<int> UpdateAsync( CancellationToken ct = default)
        {
           // _dbContext.Plans.Update(plan);//
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                {
                    Console.WriteLine(ex);
                    return 0;


                }
            }
        }
    }
}
