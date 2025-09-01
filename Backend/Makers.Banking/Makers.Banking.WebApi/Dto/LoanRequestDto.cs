namespace Makers.Banking.WebApi.Dto
{
    public class LoanRequestDto
    {
        public decimal Amount { get; set; }
        public int TermMonths { get; set; }
    }
}
