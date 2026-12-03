using CruxIT.Library.API;
using CruxIT.Library.API.Middlewares;
using CruxIT.Library.API.Tests.Fixtures;
using Microsoft.AspNetCore.Http;

namespace CruxIT.Library.API.Tests.Middlewares;

public sealed class RequestLoggingTests
{
    [Theory]
    [InlineData("POST", "/api/items", StatusCodes.Status201Created, "Created", "Ada")]
    [InlineData("GET", "/api/categories/999", StatusCodes.Status404NotFound, "NotFound", null)]
    public async Task InvokeAsync_LogsRequestContextAfterCallingNext(
        string method, string path, int statusCode, string statusName, string? userName)
    {
        var logger = new CapturingLogger<RequestLogging>();
        var middleware = new RequestLogging(context =>
        {
            context.Response.StatusCode = statusCode;
            context.Items[CxLibraryApiConstValues.UserNameTag] = userName;
            return Task.CompletedTask;
        }, logger);
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;
        context.Request.Headers.UserAgent = "test-agent";

        await middleware.InvokeAsync(context);

        var message = Assert.Single(logger.Messages);
        Assert.Contains($"Method: {method}", message);
        Assert.Contains($"Path: {path}", message);
        Assert.Contains($"UserName: {userName}, RoleId:", message);
        Assert.Contains($"Status: {statusName}", message);
    }
}
