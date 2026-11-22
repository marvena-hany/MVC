namespace MVC.Entites
{
    public class plan :BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemeberShip> PlanSubscriptions { get; set; } = null!;
    }
}

