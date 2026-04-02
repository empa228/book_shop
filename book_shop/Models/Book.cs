using System;
using System.Collections.Generic;

namespace book_shop.Models;

public partial class Book
{
    public int BookId { get; set; }

    public string Isbn { get; set; } = null!;

    public string Title { get; set; } = null!;

    public int AuthorId { get; set; }

    public int GenreId { get; set; }

    public int PublisherId { get; set; }

    public int? PublicationYear { get; set; }

    public int? PageCount { get; set; }

    public int? TotalCopies { get; set; }

    public int? AvailableCopies { get; set; }

    public string? Annotation { get; set; }

    public virtual Author Author { get; set; } = null!;

    public virtual ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();

    public virtual Genre Genre { get; set; } = null!;

    public virtual Publisher Publisher { get; set; } = null!;
}
