using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
    {
        public void Configure(EntityTypeBuilder<Assessment> builder)
        {
            builder.ToTable("Assessments", t =>
            {
                t.HasCheckConstraint("CK_Assessments_MaxScore", "[MaxScore] > 0");
                t.HasCheckConstraint("CK_Assessments_Weight", "[Weight] > 0 AND [Weight] <= 100");
            });

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Title).IsRequired().HasMaxLength(100);

            builder.Property(a => a.Type).IsRequired();

            builder.Property(a => a.MaxScore).HasPrecision(5, 2).IsRequired();

            builder.Property(a => a.Weight).HasPrecision(5, 2).IsRequired();

            builder.Property(a => a.AssessmentDate).IsRequired();

            builder.HasOne(a => a.ClassSubject).WithMany(cs => cs.Assessments).HasForeignKey(a => a.ClassSubjectId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
