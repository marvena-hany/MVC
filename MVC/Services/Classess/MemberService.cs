using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Members;
using System.Linq;
using MVC.Entites;
using MVC.ViewModels;

namespace MVC.Services.Classess
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
          _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
            if (!isOldEnough) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct)) return false;
            var member = _mapper.Map<Member>(model);
            var result = await _memberRepository.AddAsync(member, ct) > 0;
            return result;

        }
        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);
        }


        public async Task<MemberDeatilsViewModel?> GetMemberDeatilsViewAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member is null) return null;

            var viewmodel = _mapper.Map<MemberDeatilsViewModel>(member);
            var membership = member.MemberShip.FirstOrDefault();
            if (membership is not null)
            {
                viewmodel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";
            }

            return viewmodel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberTOUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
            
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
           var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct)) return false;
            _mapper.Map(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;
        }
    }
}
