using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Domain.Users;

namespace Domain.Entities;

public sealed class Cart : BaseEntity<int>
{
    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }

    [ForeignKey(nameof(Product))]
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public Customer Customer{ get; set; } = null!;
    public Product Product { get; set; } = null!;
}
