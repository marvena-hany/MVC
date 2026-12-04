using MVC.Entites;

namespace MVC.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct= default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);
        Task<int> AddAsync(Member entity, CancellationToken ct = default);
    }
}
