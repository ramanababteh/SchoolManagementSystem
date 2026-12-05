using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.NationalId).IsRequired().HasMaxLength(20);

            builder.Property(s => s.FirstName).IsRequired().HasMaxLength(50);

            builder.Property(s => s.LastName).IsRequired().HasMaxLength(50);

            builder.Property(s => s.DateOfBirth).IsRequired();

            builder.Property(s => s.Gender).IsRequired();

            builder.Property(s => s.Address).IsRequired().HasMaxLength(250);

            builder.Property(s => s.AdmissionDate).IsRequired();

            builder.Property(s => s.GuardianRelationship).IsRequired().HasMaxLength(50);

            builder.Property(s => s.Status).IsRequired();

            builder.HasIndex(s => s.NationalId).IsUnique();
        }
    }
}
