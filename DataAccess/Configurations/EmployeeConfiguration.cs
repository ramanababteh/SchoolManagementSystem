using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.NationalId).IsRequired().HasMaxLength(20);

            builder.Property(e => e.FirstName).IsRequired().HasMaxLength(50);

            builder.Property(e => e.LastName).IsRequired().HasMaxLength(50);

            builder.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.Property(e => e.HireDate).IsRequired();

            builder.Property(e => e.Gender).IsRequired();

            builder.Property(e => e.Position).IsRequired();

            builder.Property(e => e.Specialization).HasMaxLength(100);

            builder.Property(e => e.IsActive).IsRequired();

            builder.HasIndex(e => e.NationalId).IsUnique();

            builder.HasOne(e => e.User).WithOne(u => u.Employee).HasForeignKey<Employee>(e => e.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.UserId).IsUnique().HasFilter("[UserId] IS NOT NULL");
        }
    }
}
