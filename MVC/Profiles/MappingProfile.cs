using AutoMapper;
using MVC.Entites;
using MVC.ViewModels;
using MVC.ViewModels.Members;
using MVC.ViewModels.Memberships;

namespace MVC.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMembership();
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
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

            // From UpdateMemberViewModel To Member
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, o => o.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });
        }
        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
             CreateMap<plan, PlanSelectListViewModel>();

        }
    }
}