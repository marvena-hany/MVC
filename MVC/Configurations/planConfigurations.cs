using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entites;

namespace MVC.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<plan>
    {
        public void Configure(EntityTypeBuilder<plan> builder)
        {
            builder.Property(X => X.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("PLanDurationCheck", "DurationDays Between 1 and 365");
            });
        }
    }
}
