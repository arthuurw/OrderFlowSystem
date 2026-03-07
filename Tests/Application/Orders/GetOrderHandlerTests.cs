using Application.Orders.Get;
using Domain.Common;
using Domain.Orders;
using FluentAssertions;
using Moq;

namespace Tests.Application.Orders;

public class GetOrderHandlerTests
{
    private readonly Mock<IOrderRepository> _repositoryMock = new();
    private readonly GetOrderHandler _handler;

    public GetOrderHandlerTests()
    {
        _handler = new GetOrderHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsOrder()
    {
        var order = new Order("Arthur", 200m);
        _repositoryMock
            .Setup(r => r.GetByIdAsync(order.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _handler.Handle(new GetOrderQuery(order.Id), CancellationToken.None);

        result.Should().Be(order);
    }

    [Fact]
    public async Task Handle_NonExistingId_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repositoryMock
            .Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        Func<Task> act = () => _handler.Handle(new GetOrderQuery(id), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Order {id} not found.");
    }
}
