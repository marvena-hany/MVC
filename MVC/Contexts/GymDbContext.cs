using MVC.Entites.Identity;
using Microsoft.EntityFrameworkCore;
using MVC.Entites;
using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace MVC.Contexts
{
    public class GymDbContext: IdentityDbContext<ApplicationUser>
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
            base.OnModelCreating(modelBuilder);
        }
        #region DbSet
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<plan> Plans { get; set; }
        public DbSet<Session> Sessions { get; set; }
        #endregion
    }
}
