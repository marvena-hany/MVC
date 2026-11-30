using MVC.Repositories.Classes;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Plans;

namespace MVC.Services.Classess
{

    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModels>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct: ct);
            return plans.Select(P => new PlanViewModels
            {
                Id = P.Id,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
                Name = P.Name,
                Price = P.Price
            }).OrderBy(p => p.DurationDays);
            
        }

        public async Task<UpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;

            if (await HasCurrentMembershipsAsync(planId, ct)) return null;
           
            return new UpdateViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }

        public async Task<bool> ToggleActivationAsync(int planid, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planid, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipsAsync(planid, ct)))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await HasCurrentMembershipsAsync(id, ct)) return false;
            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync( ct) > 0;
        }
        #region Helper Methods
        private Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            var now = DateTime.Now;
            return _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > now, ct);
        }
        #endregion
    }
}
