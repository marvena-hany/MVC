using AutoMapper;
using MVC.Entites;
using MVC.ViewModels;
using MVC.ViewModels.Members;

namespace MVC.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }
       private void MapMember()
        {
            // From Member To MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            // From Member To MemberDetailsViewModel
            CreateMap<Member, MemberDeatilsViewModel>()
      .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.Street}-{s.Address.City}"))
      .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberShip.Select(mp => mp.Plan.Name).FirstOrDefault()))
      .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberShip.Any()
          ? s.MemberShip.First().StartDate.ToShortDateString() : null))
      .ForMember(d => d.MembershipStatus, o => o.Ignore());

            // From CreateMemberViewModel To Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));
        }
    }
}