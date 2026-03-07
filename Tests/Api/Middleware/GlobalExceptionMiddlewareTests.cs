using Api.Middleware;
using Domain.Common;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;

namespace Tests.Api.Middleware;

public class GlobalExceptionMiddlewareTests
{
    private readonly Mock<ILogger<GlobalExceptionMiddleware>> _loggerMock = new();

    private (DefaultHttpContext context, GlobalExceptionMiddleware middleware) CreateSut(RequestDelegate next)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var middleware = new GlobalExceptionMiddleware(next, _loggerMock.Object);
        return (context, middleware);
    }

    [Fact]
    public async Task InvokeAsync_NoException_CallsNextAndPreservesStatus()
    {
        var nextCalled = false;
        var (context, middleware) = CreateSut(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });

        await middleware.InvokeAsync(context);

        nextCalled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_ValidationException_Returns400WithProblemJson()
    {
        var (context, middleware) = CreateSut(_ => throw new ValidationException("Customer name is required."));

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        context.Response.ContentType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task InvokeAsync_NotFoundException_Returns404WithProblemJson()
    {
        var (context, middleware) = CreateSut(_ => throw new NotFoundException("Order not found."));

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        context.Response.ContentType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task InvokeAsync_ConflictException_Returns409WithProblemJson()
    {
        var (context, middleware) = CreateSut(_ => throw new ConflictException("Duplicate order."));

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
        context.Response.ContentType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task InvokeAsync_UnhandledException_Returns500WithProblemJson()
    {
        var (context, middleware) = CreateSut(_ => throw new InvalidOperationException("Something went wrong."));

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        context.Response.ContentType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task InvokeAsync_UnhandledException_ResponseBodyContainsGenericMessage()
    {
        var (context, middleware) = CreateSut(_ => throw new Exception("internal details"));

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync(TestContext.Current.CancellationToken);

        body.Should().Contain("An unexpected error occurred.");
        body.Should().NotContain("internal details");
    }

    [Fact]
    public async Task InvokeAsync_ValidationException_ResponseBodyContainsExceptionMessage()
    {
        var (context, middleware) = CreateSut(_ => throw new ValidationException("Customer name is required."));

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync(TestContext.Current.CancellationToken);

        body.Should().Contain("Customer name is required.");
    }
}