using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class SectionConfiguration : IEntityTypeConfiguration<Section>
    {
        public void Configure(EntityTypeBuilder<Section> builder)
        {
            builder.ToTable("Sections", t =>
            {
                t.HasCheckConstraint("CK_Sections_Capacity", "[Capacity] > 0");
            });

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(50);

            builder.Property(s => s.GradeLevel).IsRequired();

            builder.Property(s => s.Hall).IsRequired().HasMaxLength(50);

            builder.Property(s => s.Capacity).IsRequired();

            builder.HasIndex(s => new { s.AcademicYearId, s.GradeLevel, s.Name }).IsUnique();
        }
    }

}
