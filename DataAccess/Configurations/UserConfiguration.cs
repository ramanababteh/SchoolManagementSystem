using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.EmployeeId).IsRequired();

            builder.Property(u => u.UserName).IsRequired().HasMaxLength(50);

            builder.Property(u => u.Email).IsRequired().HasMaxLength(256);

            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);

            builder.Property(u => u.Role).IsRequired();

            builder.Property(u => u.IsActive).IsRequired();

            builder.HasIndex(u => u.UserName).IsUnique();

            builder.HasIndex(u => u.Email).IsUnique();

            builder.HasOne(u => u.Employee).WithOne(e => e.User).HasForeignKey<User>(u => u.EmployeeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(u => u.EmployeeId).IsUnique();
        }
    }
}
