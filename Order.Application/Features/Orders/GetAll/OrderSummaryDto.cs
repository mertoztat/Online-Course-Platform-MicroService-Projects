namespace Order.Application.Features.Orders.GetAll;

// one row of the order list, the lines and the address are only in the detail (GetById)
public record OrderSummaryDto(
    Guid Id,
    string Code,
    string Status,
    DateTime Created,
    int ItemCount,
    decimal TotalPrice,
    decimal TotalPriceWithAppliedDiscount);

public record OrderListDto(List<OrderSummaryDto> Items, int Page, int PageSize, int TotalCount);
