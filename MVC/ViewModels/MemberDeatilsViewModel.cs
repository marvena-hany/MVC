using MVC.ViewModels.Members;

namespace MVC.ViewModels
{
    public class MemberDeatilsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? PlanName { get; set; } = null!;
        public string? MembershipStatus { get; set; } = null!;
        public string? MembershipStartDate { get; set; } = null!;
        public string? MembershipEndDate { get; set; } = null!;
    }
}
