using IPB2.LibraryBookLendingApi.Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPB2.LibraryBookLendingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnController : ControllerBase
    {
        private readonly HRSystemContext _db;

        public ReturnController()
        {
            _db = new HRSystemContext();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var item = await _db.Transactions
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
                return NotFound();

            item.ReturnDate = DateTime.Now;

            await _db.SaveChangesAsync();

            return Ok(item);
        }

        [HttpGet("ReturnedBooks")]
        public async Task<IActionResult> ReturnedBooks(int pageNo = 1, int pageSize = 10)
        {
            var query = _db.Transactions
                .AsNoTracking()
                .Where(x => x.ReturnDate != null)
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