using IPB2.LibraryBookLendingApi.Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPB2.LibraryBookLendingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowController : ControllerBase
    {
        private readonly HRSystemContext _db;

        public BorrowController()
        {
            _db = new HRSystemContext();
        }

        [HttpPost]
        public async Task<IActionResult> BorrowBook(Transaction transaction)
        {
            transaction.BorrowDate = DateTime.Now;

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();

            return Ok(transaction);
        }

        [HttpGet("BorrowedBooks")]
        public async Task<IActionResult> BorrowedBooks(int pageNo = 1, int pageSize = 10)
        {
            var query = _db.Transactions
                .AsNoTracking()
                .Where(x => x.ReturnDate == null)
                .OrderBy(x => x.Id);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                PageNo = pageNo,
                PageSize = pageSize,
                TotalCount = totalCount,
                PageCount = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = data
            });
        }
    }
}