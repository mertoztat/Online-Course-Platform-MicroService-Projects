using Discount.API.Repositories;

namespace Discount.API.Features.Discounts;

public class DiscountCode : BaseEntity
{
    public Guid? UserId { get; set; }

    public List<Guid>? UsedBy { get; set; }

    // percentage: 20 => 20% off
    public decimal Rate { get; set; }

    public string Code { get; set; } = default!;

    public DateTime Created { get; set; }

    // null until the discount code is changed for the first time
    public DateTime? Updated { get; set; }

    public DateTime Expired { get; set; }

    public bool BelongsToAnother(Guid userId) => UserId is not null && UserId != userId;

    public bool IsUsedBy(Guid userId) => UsedBy?.Contains(userId) == true;

    public void MarkAsUsedBy(Guid userId) => UsedBy = [.. UsedBy ?? [], userId];
}
