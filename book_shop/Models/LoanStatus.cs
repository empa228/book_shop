using System;
using System.Collections.Generic;

namespace book_shop.Models;

public partial class LoanStatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();
}
