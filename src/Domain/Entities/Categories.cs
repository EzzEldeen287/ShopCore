using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public sealed class Category : BaseEntity<Guid>
{
    public string Name { get; set; }
    public string Slug { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}
