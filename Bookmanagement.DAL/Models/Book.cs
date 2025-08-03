using System;
using System.Collections.Generic;

namespace Bookmanagement.DAL.Models;

public partial class Book
{
    public int BookId { get; set; }

    public int CategoryId { get; set; }

    public string Title { get; set; } = null!;

    public int? Rating { get; set; }

    public decimal Price { get; set; }

    public int? ViewCount { get; set; }

    public int? QuantityInStock { get; set; }

    public int? QuantitySold { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public string? Description { get; set; }

    public string? Image { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
}
