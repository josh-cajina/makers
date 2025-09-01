using Makers.Banking.Domain.Entities;
using Makers.Banking.Domain.Enums;

namespace Makers.Banking.Application.Infrastructure.Interfaces
{
    public interface ILoanRepository : IDisposable
    {
        Task<Loan?> GetByIdAsync(Guid id);
        Task<IEnumerable<Loan>> GetByUserAsync(Guid userId);
        Task<IEnumerable<Loan>> GetAllAsync();
        Task AddAsync(Loan loan);
        Task<bool> UpdateStatusAsync(Guid loanId, LoanStatus newStatus);
    }
}
