using Microsoft.EntityFrameworkCore;
using MVC.Contexts;
using MVC.Entites;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>,IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
        
        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct)
     => await _dbContext.Members.AsNoTracking()
         .Include(m => m.MemberShip
         .Where(mp => mp.EndDate > now)
         .OrderBy(mp => mp.StartDate)
         .Take(1))
         .ThenInclude(mp => mp.Plan)
         .FirstOrDefaultAsync(m => m.Id == id, ct);

    }
}
