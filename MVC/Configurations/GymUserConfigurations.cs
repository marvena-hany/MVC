using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entites;

namespace MVC.Configurations
{
    public class GymUserConfigurations<T>:IEntityTypeConfiguration<T>where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(X => X.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.ComplexProperty(X => X.Address);
            builder.HasIndex(E => E.Email).IsUnique();
            builder.HasIndex(E => E.Phone).IsUnique();
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '%@%'");
                T.HasCheckConstraint("GymUser_PhoneCheck", " LEN(Phone) = 11 And (phone LIKE '010%' OR phone LIKE '011%' OR phone LIKE '012%')");
            });
        }
    }
}
