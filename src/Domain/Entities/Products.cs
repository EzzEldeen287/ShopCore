using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Domain.Users;
using SharedKernel.Enums;

namespace Domain.Entities;

public sealed class Product : BaseEntity<Guid>
{
    public string Name { get; set; }
    [ForeignKey(nameof(Seller))]
    public Guid SellerId { get; set; }
    [ForeignKey(nameof(Category))]
    public Guid CategoryId { get; set; }
    public string Slug { get; set; }
    public string Sku { get; set; }
    public string Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ActualPrice { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal ListPrice { get; set; }
    public Currency Currency { get; set; }
    public int Quantity { get; set; }
    public bool IsActive { get; set; }

    public Category Category { get; set; } = null!;
    public Seller Seller { get; set; } = null!;

}
