using MicroService.Shared;

namespace Order.Application.Features.Orders.Create;

public record CreateOrderCommand(Guid BuyerId, AddressDto Address) : IRequestByServiceResult<CreateOrderResponse>;

public record AddressDto(string Line, string District, string City, string ZipCode);
