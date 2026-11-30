using MVC.Entites;

namespace MVC.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct= default);
    }
}
