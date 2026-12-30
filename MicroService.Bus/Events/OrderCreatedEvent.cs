namespace MicroService.Bus.Events;

public record OrderCreatedEvent(Guid OrderId, Guid UserId, string? CouponCode);
