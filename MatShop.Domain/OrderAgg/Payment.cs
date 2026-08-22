
using MatShop.Domain.Shared;

namespace MatShop.Domain.OrderAgg;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public long Amount { get; set; }
    public string? Authority { get; set; }
    public string? RefId { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime? VerifiedAt { get; set; }

    public Order Order { get; set; } = default!;
}

