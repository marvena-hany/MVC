using MVC.ViewModels;
using MVC.ViewModels.Members;

namespace MVC.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default);
        Task<MemberDeatilsViewModel?> GetMemberDeatilsViewAsync(int memberId, CancellationToken ct = default);
        Task<bool>CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
    }
}
