using System;
using System.Collections.Generic;

namespace IPB2.LibraryBookLendingApi.Database.Models;

public partial class Transaction
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public int MemberId { get; set; }

    public DateTime? IssueDate { get; set; }

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public string? Status { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
}
