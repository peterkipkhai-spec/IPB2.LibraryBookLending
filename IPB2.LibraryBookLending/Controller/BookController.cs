using IPB2.LibraryBookLendingApi.Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPB2.LibraryBookLendingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly HRSystemContext _db;

        public BooksController()
        {
            _db = new HRSystemContext();
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(int pageNo, int pageSize)
        {
            var lst = await _db.Books
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(lst);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList(int pageNo = 1, int pageSize = 10)
        {
            if (pageNo <= 0) pageNo = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _db.Books
                .AsNoTracking()
                .OrderBy(x => x.Id);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.Author,
                    x.Category,
                    x.AvailableCopies
                })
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

        [HttpGet("CategoryList")]
        public async Task<IActionResult> GetCategoryList()
        {
            var categories = await _db.Books
                .AsNoTracking()
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("Search")]
        public async Task<IActionResult> Search(string? keyword = null, int pageNo = 1, int pageSize = 10)
        {
            var query = _db.Books
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(x =>
                    x.Title.Contains(keyword) ||
                    x.Author.Contains(keyword));
            }

            query = query.OrderBy(x => x.Id);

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