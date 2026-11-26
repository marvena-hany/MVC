using Microsoft.EntityFrameworkCore;
using MVC.Entites;
using System.Reflection;
namespace MVC.Contexts
{
    public class GymDbContext: DbContext
    {
        public  GymDbContext(DbContextOptions<GymDbContext> options):base(options)
        { 
        
        
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=True");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        #region DbSet
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemeberShip> MemberShips { get; set; }
        public DbSet<plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        #endregion
    }
}
