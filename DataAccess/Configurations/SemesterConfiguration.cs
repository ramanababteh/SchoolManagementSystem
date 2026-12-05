using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
    {
        public void Configure(EntityTypeBuilder<Semester> builder)
        {
            builder.ToTable("Semesters");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(50);

            builder.Property(s => s.StartDate).IsRequired();

            builder.Property(s => s.EndDate).IsRequired();

            builder.Property(s => s.Status).IsRequired();

            builder.HasIndex(s => new { s.AcademicYearId, s.Name }).IsUnique();
        }
    }
}
