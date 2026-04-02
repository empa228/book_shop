using System;
using System.Collections.Generic;

namespace book_shop.Models;

public partial class BookLoan
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int BookId { get; set; }

    public DateOnly LoanDate { get; set; }

    public DateOnly DueDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public int StatusId { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual LoanStatus Status { get; set; } = null!;

    public virtual Users User { get; set; } = null!;
}
