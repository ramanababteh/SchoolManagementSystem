using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class GuardianConfiguration : IEntityTypeConfiguration<Guardian>
    {
        public void Configure(EntityTypeBuilder<Guardian> builder)
        {
            builder.ToTable("Guardians");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.NationalId).IsRequired().HasMaxLength(20);

            builder.Property(g => g.FirstName).IsRequired().HasMaxLength(50);

            builder.Property(g => g.LastName).IsRequired().HasMaxLength(50);

            builder.Property(g => g.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.Property(g => g.Gender).IsRequired();

            builder.HasIndex(g => g.NationalId).IsUnique();

            builder.HasMany(g => g.Students).WithOne(s => s.Guardian).HasForeignKey(s => s.GuardianId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
