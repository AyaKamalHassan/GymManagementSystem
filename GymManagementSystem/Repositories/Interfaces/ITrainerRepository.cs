using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken ct = default);
       Task<int> AddAsync(Trainer model, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);

    }
}
