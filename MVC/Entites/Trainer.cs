using MVC.Entites.Enums;

namespace MVC.Entites
{
    public class Trainer :GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialities Specialities { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}

