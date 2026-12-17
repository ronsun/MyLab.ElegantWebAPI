using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MyLab.ElegantWebAPI.ApiGateway.Middlewares;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace MyLab.ElegantWebAPI.ApiGateway.UnitTests.Middlewares;

public sealed class GlobalExceptionHandlingMiddlewareTests
{
    [Test]
    public async Task InvokeAsync_NextThrows_LogsErrorAndReturnsInternalServerError()
    {
        // Arrange
        var next = Substitute.For<RequestDelegate>();
        next.Invoke(Arg.Any<HttpContext>()).Throws(new InvalidOperationException("Boom"));
        var logger = Substitute.For<ILogger<GlobalExceptionHandlingMiddleware>>();
        var middleware = new GlobalExceptionHandlingMiddleware(next, logger);
        var context = new DefaultHttpContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        // LogError is an extension method, so check the underlying ILogger.Log call; its state type is internal, hence Arg.AnyType.
        logger.Received(1).Log(
            LogLevel.Error,
            Arg.Any<EventId>(),
            Arg.Any<Arg.AnyType>(),
            Arg.Any<Exception?>(),
            Arg.Any<Func<Arg.AnyType, Exception?, string>>());
    }
}
