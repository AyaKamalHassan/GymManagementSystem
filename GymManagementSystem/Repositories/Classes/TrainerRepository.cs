using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {

        private readonly GymDbContext _dbContext;
        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Trainer model, CancellationToken ct = default)
        {
            _dbContext.Trainers.Add(model);
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AnyAsync(expression, ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {    

            _dbContext.Trainers.Remove(trainer);
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.ToString());
                return 0;
            }

        }
        

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.FirstOrDefaultAsync(expression, ct);
        }

        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.ToString());
                return 0;
            }
        }
    }
}
