using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MVC.Repositories.Interfaces;
using MVC.Services.Interfaces;
using MVC.ViewModels.Members;
using System.Linq;
using MVC.Entites;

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
        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var Members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(Members);
        }



    }
}
