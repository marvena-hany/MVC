using MVC.ViewModels.Memberships;

namespace MVC.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
