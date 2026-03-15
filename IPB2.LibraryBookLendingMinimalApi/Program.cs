using IPB2.LibraryBookLendingApi.Database.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<HRSystemContext>(options =>
{
    // recommended to configure connection here
    // options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Service Injection Example
builder.Services.AddScoped<ITestService, LibraryService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// =========================
// BOOKS API
// =========================

app.MapGet("/api/Books", async (HRSystemContext db, int pageNo, int pageSize) =>
{
    var lst = await db.Books
        .Skip((pageNo - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return Results.Ok(lst);
})
.WithName("GetBooks")
.WithOpenApi();


app.MapGet("/api/Books/List", async (HRSystemContext db, int pageNo = 1, int pageSize = 10) =>
{
    if (pageNo <= 0) pageNo = 1;
    if (pageSize <= 0) pageSize = 10;

    var query = db.Books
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

    var response = new
    {
        PageNo = pageNo,
        PageSize = pageSize,
        TotalCount = totalCount,
        PageCount = (int)Math.Ceiling(totalCount / (double)pageSize),
        Data = data
    };

    return Results.Ok(response);
})
.WithName("GetBooksList")
.WithOpenApi();


app.MapGet("/api/Books/CategoryList", async (HRSystemContext db) =>
{
    var categories = await db.Books
        .AsNoTracking()
        .Select(x => x.Category)
        .Distinct()
        .OrderBy(x => x)
        .ToListAsync();

    return Results.Ok(categories);
})
.WithName("GetBookCategories")
.WithOpenApi();


app.MapGet("/api/Books/Search", async (
    HRSystemContext db,
    string? keyword = null,
    string? category = null,
    int pageNo = 1,
    int pageSize = 10) =>
{
    if (pageNo <= 0) pageNo = 1;
    if (pageSize <= 0) pageSize = 10;

    var query = db.Books
        .AsNoTracking()
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(keyword))
    {
        keyword = keyword.Trim();

        query = query.Where(x =>
            x.Title!.Contains(keyword) ||
            x.Author!.Contains(keyword));
    }

    if (!string.IsNullOrWhiteSpace(category))
    {
        category = category.Trim();

        query = query.Where(x => x.Category != null && x.Category.Trim() == category);
    }

    query = query.OrderBy(x => x.Id);

    var totalCount = await query.CountAsync();

    var data = await query
        .Skip((pageNo - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    var response = new
    {
        PageNo = pageNo,
        PageSize = pageSize,
        TotalCount = totalCount,
        PageCount = (int)Math.Ceiling(totalCount / (double)pageSize),
        Data = data
    };

    return Results.Ok(response);
})
.WithName("SearchBooks")
.WithOpenApi();


// =========================
// MEMBERS API
// =========================

app.MapGet("/api/Members", async (HRSystemContext db) =>
{       
    var lst = await db.Members.ToListAsync();
    return Results.Ok(lst);
})
.WithName("GetMembers")
.WithOpenApi();


app.MapPost("/api/Members", async (HRSystemContext db, Member member) =>
{
    db.Members.Add(member);
    await db.SaveChangesAsync();

    return Results.Ok(member);
})
.WithName("CreateMember")
.WithOpenApi();


// =========================
// BORROW BOOK
// =========================

app.MapPost("/api/Borrow", async (HRSystemContext db, Transaction transaction) =>
{
    transaction.BorrowDate = DateTime.Now;

    db.Transactions.Add(transaction);
    await db.SaveChangesAsync();

    return Results.Ok(transaction);
})
.WithName("BorrowBook")
.WithOpenApi();


// =========================
// RETURN BOOK
// =========================

app.MapPut("/api/Return/{id}", async (HRSystemContext db, int id) =>
{
    var item = await db.Transactions.FirstOrDefaultAsync(x => x.Id == id);

    if (item == null)
        return Results.NotFound("Transaction not found");

    item.ReturnDate = DateTime.Now;

    await db.SaveChangesAsync();

    return Results.Ok(item);
})
.WithName("ReturnBook")
.WithOpenApi();


// =========================
// TRANSACTIONS
// =========================

app.MapGet("/api/Transactions", async (HRSystemContext db) =>
{
    var data = await db.Transactions
        .AsNoTracking()
        .OrderBy(x => x.Id)
        .ToListAsync();

    return Results.Ok(data);
})
.WithName("GetTransactions")
.WithOpenApi();


app.Run();


// =========================
// SERVICE EXAMPLE
// =========================

public interface ITestService
{
    void Test();
}

public class LibraryService : ITestService
{
    public void Test()
    {

    }
}

public class AccountController
{
    private readonly ITestService _testService;

    public AccountController(ITestService testService)
    {
        _testService = testService;
    }

    public void Test()
    {
        _testService.Test();
    }
}