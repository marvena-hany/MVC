using MVC.Entites;

namespace MVC.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<plan>> GetAllAsync(CancellationToken ct = default);
        Task<plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);

    }

}
