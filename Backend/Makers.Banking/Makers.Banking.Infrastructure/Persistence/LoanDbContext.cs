using Makers.Banking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Makers.Banking.Infrastructure.Persistence
{
    public class LoanDbContext : DbContext
    {
        public LoanDbContext(DbContextOptions<LoanDbContext> options) : base(options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoanDbContext).Assembly);
        }
    }
}
