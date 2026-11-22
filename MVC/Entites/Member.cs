namespace MVC.Entites
{
    public class Member :GymUser
    {
        public string? photo { get; set; }
        public ICollection<MemeberShip> MemeberShip { get; set; } = new List<MemeberShip>();
    }
}
