using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoansController : ControllerBase
    {
        private readonly ILoanRepository _repository;

        public LoansController(ILoanRepository repository)
        {
            _repository = repository;
        }

        // ✅ GET: api/Loans
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Loan>>> GetLoans()
        {
            return Ok(await _repository.GetAllAsync());
        }

        // ✅ GET: api/Loans/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Loan>> GetLoan(int id)
        {
            var loan = await _repository.GetByIdAsync(id);
            if (loan == null) return NotFound();
            return Ok(loan);
        }

        // ✅ POST: api/Loans
        [HttpPost]
        public async Task<ActionResult<Loan>> PostLoan(CreateLoan createLoan)
        {
            try
            {
                var loan = new Loan
                {
                    BookId = createLoan.BookId,
                    MemberId = createLoan.MemberId,
                    LoanDate = createLoan.LoanDate,
                    ReturnDate = createLoan.ReturnDate
                };

                await _repository.AddAsync(loan);
                return CreatedAtAction(nameof(GetLoan), new { id = loan.Id }, loan);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.InnerException?.Message ?? ex.Message}");
            }
        }


        // ✅ PUT: api/Loans/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLoan(int id, Loan loan)
        {
            if (id != loan.Id) return BadRequest();
            await _repository.UpdateAsync(loan);
            return NoContent();
        }

        // ✅ DELETE: api/Loans/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
