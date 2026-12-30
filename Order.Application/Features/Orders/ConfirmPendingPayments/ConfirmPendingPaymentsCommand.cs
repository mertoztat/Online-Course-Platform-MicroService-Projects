using MicroService.Shared;

namespace Order.Application.Features.Orders.ConfirmPendingPayments;

public record ConfirmPendingPaymentsCommand : IRequestByServiceResult<ConfirmPendingPaymentsResponse>;

public record ConfirmPendingPaymentsResponse(bool RunAgain);
