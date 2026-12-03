using CruxIT.Library.API;
using CruxIT.Library.API.DTO;
using CruxIT.Library.API.Middlewares;
using CruxIT.Library.API.Tests.Fixtures;
using CruxIT.Library.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Text;
using System.Text.Json;

namespace CruxIT.Library.API.Tests.Middlewares;

public sealed class ExceptionLoggingTests
{
    [Fact]
    public async Task InvokeAsync_MapsCustomExceptionToJsonResponse()
    {
        var exception = new CxException(CxHttpStatusCode.Conflict, "Duplicate entry.")
        {
            MessageResourceKey = "DuplicateEntry",
            MessageResourceArgs = ["item-8"]
        };
        var middleware = CreateMiddleware(_ => Task.FromException(exception), Environments.Production);
        var context = CreateContext();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.Conflict, context.Response.StatusCode);
        Assert.StartsWith("application/json", context.Response.ContentType);
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body, leaveOpen: true);
        var json = await reader.ReadToEndAsync();
        var response = JsonSerializer.Deserialize<CxExceptionResponse>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.Equal("Duplicate entry.", response!.Message);
        Assert.Equal("DuplicateEntry", response.MessageResourceKey);
    }

    [Fact]
    public async Task InvokeAsync_UsesBadRequestWhenCustomExceptionHasNoStatusCode()
    {
        var middleware = CreateMiddleware(
            _ => Task.FromException(new CxException("Invalid request.")),
            Environments.Production);
        var context = CreateContext();

        await middleware.InvokeAsync(context);

        Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
        Assert.Equal("application/json", context.Response.ContentType);
        Assert.Equal(0, context.Response.Body.Length);
    }

    [Fact]
    public async Task InvokeAsync_RethrowsUnexpectedExceptionInDevelopment()
    {
        var original = new InvalidOperationException("Unexpected failure.");
        var middleware = CreateMiddleware(_ => Task.FromException(original), Environments.Development);
        var context = CreateContext();

        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context));

        Assert.Same(original, thrown);
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_WritesRequestDetailsAndNestedExceptionToFile()
    {
        var marker = Guid.NewGuid().ToString("N");
        var body = $"{{\"name\":\"{marker}\"}}";
        var context = CreateContext();
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(body));
        context.Request.Body.Position = 5;
        context.Items[CxLibraryApiConstValues.BrowserItemTag] = "Test browser";
        context.Items[CxLibraryApiConstValues.OsTag] = "Test OS";
        context.Items[CxLibraryApiConstValues.DeviceTag] = "Test device";
        context.Items[CxLibraryApiConstValues.IpAdressTag] = IPAddress.Loopback;
        context.Items[CxLibraryApiConstValues.UserIdTag] = marker;
        context.Items[CxLibraryApiConstValues.UserNameTag] = "Ada";
        context.Items[CxLibraryApiConstValues.RoleIdTag] = 7;
        context.Items[CxLibraryApiConstValues.RoleNameTag] = "Admin";
        context.Items[CxLibraryApiConstValues.LanguageTag] = "en";
        var middleware = CreateMiddleware(_ => throw new InvalidOperationException(
            $"Outer {marker}", new ArgumentException($"Inner {marker}")), Environments.Production);
        var startDate = DateTime.UtcNow.Date;

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal(5, context.Request.Body.Position);
        var directory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
        var entries = new[] { startDate, DateTime.UtcNow.Date }.Distinct()
            .Select(date => Path.Combine(directory, $"{date:yyyy-MM-dd}", "Error-Details.txt"))
            .Where(File.Exists)
            .SelectMany(path => File.ReadAllText(path).Split("______Begin______"));
        var entry = Assert.Single(entries, value => value.Contains(body, StringComparison.Ordinal));

        Assert.Contains("Request Info: Method: POST, Path: /api/test, Browser: Test browser, OS: Test OS, Device: Test device", entry);
        Assert.Contains($", IP: 127.0.0.1, UserId: {marker}, UserName: Ada, RoleId: 7, RoleName: Admin, Language: en, Status: InternalServerError", entry);
        Assert.Contains($"Request Body: {body}", entry);
        Assert.Contains($"System.InvalidOperationException: Outer {marker}", entry);
        Assert.Contains($"System.ArgumentException: Inner {marker}", entry);
        Assert.Contains("ExceptionLogging.InvokeAsync", entry);
    }

    private static ExceptionLogging CreateMiddleware(RequestDelegate next, string environmentName)
    {
        var environment = new TestWebHostEnvironment { EnvironmentName = environmentName };
        return new ExceptionLogging(
            next,
            NullLogger<ExceptionLogging>.Instance,
            environment,
            TestMapperFactory.Create());
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        context.Request.Method = "POST";
        context.Request.Path = "/api/test";
        context.Request.Body = new MemoryStream();
        return context;
    }
}
