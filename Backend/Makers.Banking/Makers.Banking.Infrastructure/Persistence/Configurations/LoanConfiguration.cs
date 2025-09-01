using Makers.Banking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Makers.Banking.Infrastructure.Persistence.Configurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(loan => loan.Id);

            builder.Property(loan => loan.Amount)
             .HasPrecision(18, 2)
             .IsRequired();

            builder.Property(loan => loan.TermMonths)
             .IsRequired();

            builder.Property(loan => loan.Status)
             .HasConversion<int>()
             .IsRequired();

            builder.Property(loan => loan.UserId)
             .IsRequired();

            builder.HasOne(loan => loan.User)
             .WithMany(user => user.Loans)
             .HasForeignKey(loan => loan.UserId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
