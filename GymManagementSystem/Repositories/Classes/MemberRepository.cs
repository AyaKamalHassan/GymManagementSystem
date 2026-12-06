using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member model, CancellationToken ct = default)
        {
            _dbContext.Members.Add(model);
            try
            {
               return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex) { 
            Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
        {
           return await _dbContext.Members.AnyAsync(expression, ct);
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
