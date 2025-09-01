using Makers.Banking.Domain.Enums;

namespace Makers.Banking.Domain.Entities
{
    public class Loan
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public int TermMonths { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Pending;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
