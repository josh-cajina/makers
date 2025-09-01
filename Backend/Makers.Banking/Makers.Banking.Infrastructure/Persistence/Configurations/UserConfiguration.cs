using Makers.Banking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Makers.Banking.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(user => user.Id);

            builder.Property(user => user.Username)
             .IsRequired()
             .HasMaxLength(100);

            builder.HasIndex(user => user.Username)
             .IsUnique();

            builder.Property(user => user.PasswordHash)
             .IsRequired()
             .HasMaxLength(200);

            builder.Property(user => user.Role)
             .IsRequired()
             .HasMaxLength(20);

            builder.HasMany(user => user.Loans)
             .WithOne(loan => loan.User)
             .HasForeignKey(loan => loan.UserId)
             .IsRequired()
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
