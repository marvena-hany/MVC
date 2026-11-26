namespace MVC.Entites
{
    public class Member :GymUser
    {
        public string? photo { get; set; }
        public ICollection<MemberShip> MemeberShip { get; set; } = new List<MemberShip>();
    }
}
