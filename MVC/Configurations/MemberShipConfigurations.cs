using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entites;

namespace MVC.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.HasOne(m => m.Plan)
                .WithMany(p => p.PlanSubscriptions)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
