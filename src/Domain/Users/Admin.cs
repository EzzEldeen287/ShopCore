using System.ComponentModel.DataAnnotations.Schema;
using SharedKernel.Enums;

namespace Domain.Users;

public sealed class Admin : BaseEntity<Guid>
{
    public User User { get; set; } = null!;
}
