using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class ClassSubjectConfiguration : IEntityTypeConfiguration<ClassSubject>
    {
        public void Configure(EntityTypeBuilder<ClassSubject> builder)
        {
            builder.ToTable("ClassSubjects");

            builder.HasKey(cs => cs.Id);

            builder.HasOne(cs => cs.Subject).WithMany(s => s.ClassSubjects).HasForeignKey(cs => cs.SubjectId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.Section).WithMany(s => s.ClassSubjects).HasForeignKey(cs => cs.SectionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.Semester).WithMany(s => s.ClassSubjects).HasForeignKey(cs => cs.SemesterId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cs => cs.Employee).WithMany(e => e.ClassSubjects).HasForeignKey(cs => cs.EmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(cs => new { cs.SubjectId, cs.SectionId, cs.SemesterId }).IsUnique();
        }
    }
}
