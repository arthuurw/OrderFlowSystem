using Domain.Common;
using Domain.Orders;
using FluentAssertions;

namespace Tests.Domain.Orders;

public class OrderTests
{
    [Fact]
    public void Should_throw_when_total_is_zero()
    {
        // act
        Action act = static () => _ = new Order("Arthur", 0);

        // assert
        act.Should().Throw<ValidationException>()
            .WithMessage("Total must be greater than zero.");
    }

    [Fact]
    public void Should_throw_when_customer_name_is_empty()
    {
        // act
        Action act = static () => _ = new Order("", 100);

        // assert
        act.Should().Throw<ValidationException>()
            .WithMessage("Customer name is required.");
    }

    [Fact]
    public void Should_create_order_when_valid()
    {
        var order = new Order("Arthur", 100);

        order.CustomerName.Should().Be("Arthur");
        order.TotalAmount.Should().Be(100);
        order.Id.Should().NotBeEmpty();
    }
}