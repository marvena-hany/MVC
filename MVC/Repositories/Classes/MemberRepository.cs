using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entites;
using MVC.Repositories.Interfaces;

namespace MVC.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipsAsync(int id, DateTime now, CancellationToken ct)
     => await _dbContext.Members.AsNoTracking()
         .Include(m => m.MemberShip
         .Where(mp => mp.EndDate > now)
         .OrderBy(mp => mp.StartDate)
         .Take(1))
         .ThenInclude(mp => mp.Plan)
         .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
}
