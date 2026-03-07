using Application.Orders.Create;
using Domain.Common;
using Domain.Orders;
using FluentAssertions;
using Moq;

namespace Tests.Application.Orders;

public class CreateOrderHandlerTests
{
    private readonly Mock<IOrderRepository> _repositoryMock = new();
    private readonly CreateOrderHandler _handler;

    public CreateOrderHandlerTests()
    {
        _handler = new CreateOrderHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesAndSavesOrder()
    {
        var command = new CreateOrderCommand("Arthur", 150m);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.CustomerName.Should().Be("Arthur");
        result.TotalAmount.Should().Be(150m);
        result.Id.Should().NotBeEmpty();
        _repositoryMock.Verify(
            r => r.SaveAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_EmptyCustomerName_ThrowsValidationException()
    {
        var command = new CreateOrderCommand("", 100m);

        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Customer name is required.");
    }

    [Fact]
    public async Task Handle_ZeroTotalAmount_ThrowsValidationException()
    {
        var command = new CreateOrderCommand("Arthur", 0m);

        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Total must be greater than zero.");
    }

    [Fact]
    public async Task Handle_NegativeTotalAmount_ThrowsValidationException()
    {
        var command = new CreateOrderCommand("Arthur", -50m);

        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("Total must be greater than zero.");
    }

    [Fact]
    public async Task Handle_ValidCommand_DoesNotSaveWhenDomainThrows()
    {
        var command = new CreateOrderCommand("", 100m);

        Func<Task> act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        _repositoryMock.Verify(
            r => r.SaveAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
