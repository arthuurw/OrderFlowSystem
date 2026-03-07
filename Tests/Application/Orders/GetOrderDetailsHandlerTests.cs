using Application.Orders.Details;
using Domain.Common;
using FluentAssertions;
using Moq;

namespace Tests.Application.Orders;

public class GetOrderDetailsHandlerTests
{
    private readonly Mock<IOrderDetailsQueries> _queriesMock = new();
    private readonly GetOrderDetailsHandler _handler;

    public GetOrderDetailsHandlerTests()
    {
        _handler = new GetOrderDetailsHandler(_queriesMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingId_ReturnsViewModel()
    {
        var id = Guid.NewGuid();
        var viewModel = new OrderDetailsViewModel
        {
            Id = id,
            CustomerName = "Arthur",
            TotalFormatted = "200.00",
            CreatedAtFormatted = "2026-03-07 10:00",
            Status = "Created"
        };
        _queriesMock
            .Setup(q => q.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(viewModel);

        var result = await _handler.Handle(id, CancellationToken.None);

        result.Should().Be(viewModel);
    }

    [Fact]
    public async Task Handle_NonExistingId_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _queriesMock
            .Setup(q => q.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderDetailsViewModel?)null);

        Func<Task> act = () => _handler.Handle(id, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Order {id} not found.");
    }
}
