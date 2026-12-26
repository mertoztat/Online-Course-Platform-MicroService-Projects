using MediatR;
using MicroService.Shared;
using Order.Application.Contracts.Persistence;

namespace Order.Application.Features.Orders.GetAll;

// the orders of one buyer, the newest first
public record GetAllOrdersQuery(Guid BuyerId, int Page, int PageSize) : IRequestByServiceResult<OrderListDto>;

public class GetAllOrdersQueryHandler(IOrderQueries orderQueries)
    : IRequestHandler<GetAllOrdersQuery, ServiceResult<OrderListDto>>
{
    public async Task<ServiceResult<OrderListDto>> Handle(GetAllOrdersQuery request,
        CancellationToken cancellationToken)
    {
        var orders = await orderQueries.GetByBuyerAsync(request.BuyerId, request.Page, request.PageSize,
            cancellationToken);

        return ServiceResult<OrderListDto>.SuccessAsOk(orders);
    }
}
