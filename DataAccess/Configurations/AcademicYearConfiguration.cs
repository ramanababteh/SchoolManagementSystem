using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class AcademicYearConfiguration : IEntityTypeConfiguration<AcademicYear>
    {
        public void Configure(EntityTypeBuilder<AcademicYear> builder)
        {
            builder.ToTable("AcademicYears");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Name).IsRequired().HasMaxLength(50);

            builder.Property(a => a.StartDate).IsRequired();

            builder.Property(a => a.EndDate).IsRequired();

            builder.Property(a => a.Status).IsRequired();

            builder.HasIndex(a => a.Name).IsUnique();

            builder.HasMany(a => a.Semesters).WithOne(s => s.AcademicYear).HasForeignKey(s => s.AcademicYearId).OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.Sections).WithOne(s => s.AcademicYear).HasForeignKey(s => s.AcademicYearId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
