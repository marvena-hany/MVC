using AutoMapper;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Memberships;

namespace MVC.Services.Classess
{
    public class MemberShipService :IMemberShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
             _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await _membershipRepository.GetAllMembershipsWithMembrAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
