using System;
using System.Collections.Generic;

namespace IPB2.LibraryBookLendingApi.Database.Models;

public partial class Book
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public string Isbn { get; set; } = null!;

    public string? Category { get; set; }

    public int? TotalCopies { get; set; }

    public int? AvailableCopies { get; set; }

    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
