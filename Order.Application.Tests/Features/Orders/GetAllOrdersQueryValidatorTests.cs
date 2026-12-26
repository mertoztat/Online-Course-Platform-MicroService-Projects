using Order.Application.Features.Orders.GetAll;

namespace Order.Application.Tests.Features.Orders;

public class GetAllOrdersQueryValidatorTests
{
    private readonly GetAllOrdersQueryValidator _validator = new();

    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 20)]
    [InlineData(GetAllOrdersQueryValidator.MaxPage, GetAllOrdersQueryValidator.MaxPageSize)]
    public void Accepts_a_page_inside_the_limits(int page, int pageSize)
    {
        Assert.True(_validator.Validate(new GetAllOrdersQuery(Guid.NewGuid(), page, pageSize)).IsValid);
    }

    [Theory]
    [InlineData(0, 20, "Page")]
    [InlineData(-1, 20, "Page")]
    [InlineData(GetAllOrdersQueryValidator.MaxPage + 1, 20, "Page")]
    [InlineData(1, 0, "PageSize")]
    [InlineData(1, GetAllOrdersQueryValidator.MaxPageSize + 1, "PageSize")]
    public void Refuses_a_page_outside_the_limits(int page, int pageSize, string field)
    {
        var result = _validator.Validate(new GetAllOrdersQuery(Guid.NewGuid(), page, pageSize));

        Assert.Equal(field, Assert.Single(result.Errors).PropertyName);
    }
}
