using FluentValidation;

namespace Order.Application.Features.Orders.GetAll;

public class GetAllOrdersQueryValidator : AbstractValidator<GetAllOrdersQuery>
{
    // the upper limit keeps the number of skipped rows inside an int
    public const int MaxPage = 1_000_000;
    public const int MaxPageSize = 50;

    public GetAllOrdersQueryValidator()
    {
        RuleFor(x => x.Page)
            .InclusiveBetween(1, MaxPage).WithMessage("{PropertyName} must be between {From} and {To}");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, MaxPageSize).WithMessage("{PropertyName} must be between {From} and {To}");
    }
}
