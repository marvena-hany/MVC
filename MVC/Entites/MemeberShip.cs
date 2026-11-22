using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace MVC.Entites
{
    public class MemeberShip : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public int PlanId { get; set; }
        public plan Plan { get; set; } = null!;

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing" : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}

