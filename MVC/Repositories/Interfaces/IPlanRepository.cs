using MVC.Entites;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<plan>> GetAllAsync(Expression<Func<plan, bool>>? predicate = null ,CancellationToken ct = default);
        Task<plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        
    }

}
