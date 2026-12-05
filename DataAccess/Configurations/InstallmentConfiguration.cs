using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class InstallmentConfiguration : IEntityTypeConfiguration<Installment>
    {
        public void Configure(EntityTypeBuilder<Installment> builder)
        {
            builder.ToTable("Installments", t =>
            {
                t.HasCheckConstraint("CK_Installments_Amount", "[Amount] > 0");
                t.HasCheckConstraint("CK_Installments_Number", "[InstallmentNumber] > 0");
            });

            builder.HasKey(i => i.Id);

            builder.Property(i => i.InstallmentNumber).IsRequired();

            builder.Property(i => i.Amount).HasPrecision(10, 3).IsRequired();

            builder.Property(i => i.DueDate).IsRequired();

            builder.Property(i => i.Status).IsRequired();

            builder.HasOne(i => i.Enrollment).WithMany(e => e.Installments).HasForeignKey(i => i.EnrollmentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => new { i.EnrollmentId, i.InstallmentNumber }).IsUnique();
        }
    }
}
