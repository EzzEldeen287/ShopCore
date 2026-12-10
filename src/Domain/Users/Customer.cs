using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities;
using SharedKernel.Enums;

namespace Domain.Users;

public sealed class Customer : BaseEntity<Guid>
{
    public User User { get; set; } = null!;
    public IReadOnlyCollection<Order> Orders { get; set; } = new List<Order>();
    public IReadOnlyCollection<Cart> MyCart { get; set; } = new List<Cart>();
}
