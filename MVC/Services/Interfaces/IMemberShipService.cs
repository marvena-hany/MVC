using MVC.ViewModels.Memberships;

namespace MVC.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMemberssForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> cancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
