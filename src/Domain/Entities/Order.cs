using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Domain.Users;
using SharedKernel.Enums;

namespace Domain.Entities;

public sealed class Order : BaseEntity<Guid>
{
    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime DeliveryDate { get; set; }
    public Customer Customer { get; set; } = null!;
    public List<OrderItems> Items{ get; set; } = [];
}
