using IPB2.LibraryBookLendingApi.Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IPB2.LibraryBookLendingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly HRSystemContext _db;

        public MembersController()
        {
            _db = new HRSystemContext();
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList(int pageNo = 1, int pageSize = 10)
        {
            var query = _db.Members
                .AsNoTracking()
                .OrderBy(x => x.Id);

            var totalCount = await query.CountAsync();

            var data = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Email,
                    x.Phone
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

        [HttpGet("Search")]
        public async Task<IActionResult> Search(string keyword)
        {
            var data = await _db.Members
                .AsNoTracking()
                .Where(x => x.Name.Contains(keyword))
                .ToListAsync();

            return Ok(data);
        }
    }
}