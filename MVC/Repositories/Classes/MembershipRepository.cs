using MVC.Contexts;
using MVC.Entites;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace MVC.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        private readonly GymDbContext _dbContext;
        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithMembrAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking()
        .Include(m => m.Plan)
        .Include(m => m.Member);

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips
                .Where(m => m.MemberId == memberId && m.EndDate > now)
                .MaxAsync(m => (DateTime?)m.EndDate, ct) ?? now;
        }

        Task<DateTime?> IMembershipRepository.GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
