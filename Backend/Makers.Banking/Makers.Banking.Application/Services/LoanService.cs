using Makers.Banking.Application.Infrastructure.Interfaces;
using Makers.Banking.Application.Interfaces;
using Makers.Banking.Domain.Entities;
using Makers.Banking.Domain.Enums;
using Microsoft.Extensions.Caching.Memory;

namespace Makers.Banking.Application.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepo;
        private readonly IMemoryCache _cache;

        public LoanService(ILoanRepository loanRepo, IMemoryCache cache)
        {
            _loanRepo = loanRepo;
            _cache = cache;
        }

        public async Task<Loan> RequestLoanAsync(Guid userId, decimal amount, int termMonths)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be > 0");
            }

            if (termMonths <= 0)
            {
                throw new ArgumentException("Term must be > 0");
            }

            var loan = new Loan
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = amount,
                TermMonths = termMonths,
                Status = LoanStatus.Pending
            };

            await _loanRepo.AddAsync(loan);
            _cache.Remove(UserLoansKey(userId));
            return loan;
        }

        public async Task<IEnumerable<Loan>> GetLoansForUserAsync(Guid userId)
        {
            var key = UserLoansKey(userId);
            if (_cache.TryGetValue(key, out IEnumerable<Loan>? cached) && cached is not null)
                return cached;

            var loans = await _loanRepo.GetByUserAsync(userId);
            _cache.Set(key, loans, TimeSpan.FromMinutes(5));
            return loans;
        }

        public Task<IEnumerable<Loan>> GetAllLoansAsync() => _loanRepo.GetAllAsync();

        public async Task<bool> ApproveLoanAsync(Guid loanId)
        {
            var ok = await _loanRepo.UpdateStatusAsync(loanId, LoanStatus.Approved);
            return ok;
        }

        public async Task<bool> RejectLoanAsync(Guid loanId)
        {
            var ok = await _loanRepo.UpdateStatusAsync(loanId, LoanStatus.Rejected);
            return ok;
        }

        private static string UserLoansKey(Guid userId) => $"User_{userId}_Loans";

        public void Dispose()
        {
            _loanRepo?.Dispose();
        }
    }
}
