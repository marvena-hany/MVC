using MVC.ViewModels.Members;

namespace MVC.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default);
    }
}
