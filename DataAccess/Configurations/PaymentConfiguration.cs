using Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments", t =>
            {
                t.HasCheckConstraint("CK_Payments_Amount", "[Amount] > 0");
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount).HasPrecision(10, 3).IsRequired();

            builder.Property(p => p.PaymentDate).IsRequired();

            builder.Property(p => p.PaymentMethod).IsRequired();

            builder.HasOne(p => p.Installment).WithMany(i => i.Payments).HasForeignKey(p => p.InstallmentId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.ReceivedByEmployee).WithMany(e => e.ReceivedPayments).HasForeignKey(p => p.ReceivedByEmployeeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
