using MVC.Entites;
using System.Linq.Expressions;

namespace MVC.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);
    }
}
       
