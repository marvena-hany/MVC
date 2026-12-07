using MVC.Entites;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithMembrAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}