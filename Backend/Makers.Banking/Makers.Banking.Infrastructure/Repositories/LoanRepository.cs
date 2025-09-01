using Makers.Banking.Application.Infrastructure.Interfaces;
using Makers.Banking.Domain.Entities;
using Makers.Banking.Domain.Enums;
using Makers.Banking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Makers.Banking.Infrastructure.Repositories
{

    public class LoanRepository : ILoanRepository
    {
        private readonly LoanDbContext _db;
        public LoanRepository(LoanDbContext db) => _db = db;

        public async Task AddAsync(Loan loan)
        {
            _db.Loans.Add(loan);
            await _db.SaveChangesAsync();
        }

        public Task<Loan?> GetByIdAsync(Guid id) =>
            _db.Loans.Include(loan => loan.User).FirstOrDefaultAsync(loan => loan.Id == id);

        public async Task<IEnumerable<Loan>> GetByUserAsync(Guid userId) =>
            await _db.Loans.Where(loan => loan.UserId == userId).ToListAsync();

        public async Task<IEnumerable<Loan>> GetAllAsync() => await _db.Loans.Include(loan => loan.User).ToListAsync();

        public async Task<bool> UpdateStatusAsync(Guid loanId, LoanStatus newStatus)
        {
            var loan = await _db.Loans.FindAsync(loanId);
            if (loan is null)
            {
                return false;
            }

            loan.Status = newStatus;

            await _db.SaveChangesAsync();

            return true;
        }

        public void Dispose() => _db?.Dispose();
    }
}
