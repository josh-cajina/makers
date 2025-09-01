using Makers.Banking.Application.Services;
using Makers.Banking.Domain.Entities;
using Makers.Banking.Domain.Enums;
using Makers.Banking.WebApi.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Makers.Banking.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LoansController : ControllerBase
    {
        private readonly LoanService _loanService;
        public LoansController(LoanService loanService) => _loanService = loanService;

        [HttpPost("request")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult> RequestLoan([FromBody] LoanRequestDto dto)
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(uid)) return Unauthorized("Usuario no identificado");
            var userId = Guid.Parse(uid);

            var loan = await _loanService.RequestLoanAsync(userId, dto.Amount, dto.TermMonths);
            return Ok(loan);
        }

        [HttpGet("my")]
        [Authorize(Roles = "User")]
        public async Task<ActionResult<IEnumerable<Loan>>> GetMyLoans()
        {
            var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(uid)) return Unauthorized("Usuario no identificado");
            var userId = Guid.Parse(uid);

            var loans = await _loanService.GetLoansForUserAsync(userId);
            return Ok(loans);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Loan>>> GetAllLoans()
        {
            var loans = await _loanService.GetAllLoansAsync();
            return Ok(loans);
        }

        [HttpPost("{loanId:guid}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> ApproveLoan(Guid loanId)
        {
            var ok = await _loanService.ApproveLoanAsync(loanId);
            if (!ok) return NotFound($"Préstamo {loanId} no encontrado");
            return Ok(new { loanId, status = LoanStatus.Approved });
        }

        [HttpPost("{loanId:guid}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> RejectLoan(Guid loanId)
        {
            var ok = await _loanService.RejectLoanAsync(loanId);
            if (!ok) return NotFound($"Préstamo {loanId} no encontrado");
            return Ok(new { loanId, status = LoanStatus.Rejected });
        }
    }
}
