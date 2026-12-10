using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities;
using SharedKernel.Enums;

namespace Domain.Users;

public sealed class Seller : BaseEntity<Guid>
{
    public User User { get; set;  } = null!;
    public IReadOnlyCollection<Product> Products { get; set; } = new List<Product>();
}
