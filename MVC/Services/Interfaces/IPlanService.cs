using MVC.ViewModels.Plans;

namespace MVC.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModels>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planid, CancellationToken ct = default);
    }
}

