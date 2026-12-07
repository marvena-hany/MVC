using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entites;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;
using System.Numerics;

namespace MVC.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
           _dbContext = dbContext;
        }

        public async Task<IEnumerable<plan>> GetAllAsync(Expression<Func<plan, bool>>? predicate = null , CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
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
    }
}
