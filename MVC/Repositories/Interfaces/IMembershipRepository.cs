using MVC.Entites;
using MVC.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct = default);
    }
}
