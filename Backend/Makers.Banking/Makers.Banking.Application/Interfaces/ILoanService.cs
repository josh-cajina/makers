using Makers.Banking.Domain.Entities;

namespace Makers.Banking.Application.Interfaces
{
    public interface ILoanService : IDisposable
    {
        Task<Loan> RequestLoanAsync(Guid userId, decimal amount, int termMonths);
        Task<IEnumerable<Loan>> GetLoansForUserAsync(Guid userId);
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<bool> ApproveLoanAsync(Guid loanId);
        Task<bool> RejectLoanAsync(Guid loanId);
    }
}
