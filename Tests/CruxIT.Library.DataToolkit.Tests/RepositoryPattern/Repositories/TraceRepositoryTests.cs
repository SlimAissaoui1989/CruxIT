using CruxIT.Library.DataToolkit.EntityFramework.Entities;
using CruxIT.Library.DataToolkit.EntityFramework.Enums;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxIT.Library.DataToolkit.Tests.Fixtures;
using CruxIT.Library.DataToolkit.Tests.TestData.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CruxIT.Library.DataToolkit.Tests.RepositoryPattern.Repositories;

public sealed class TraceRepositoryTests
{
    [Theory]
    [InlineData(false, "Name")]
    [InlineData(true, "name")]
    public async Task AddAsync_WithCurrentUser_RecordsEntityChange(bool customizeOptions, string nameProperty)
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var context = database.CreateContext();
        var unitOfWork = new UnitOfWork(context, database.Mapper)
        {
            CurrentUserId = Guid.NewGuid(),
            CurrentUserName = "Ada"
        };
        if (customizeOptions)
            unitOfWork.Trace.SerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var repository = new Repository<TestRecord, int>(unitOfWork, database.Mapper);

        await repository.AddAsync(new TestRecord { Name = "Traced entity" });
        await unitOfWork.SaveChangesAsync();

        var trace = await context.Traces.SingleAsync();
        Assert.Equal(nameof(TestRecord), trace.TableName);
        Assert.Equal(unitOfWork.CurrentUserId, trace.UserId);
        Assert.Equal("Ada", trace.UserName);
        Assert.Equal(ActionTypes.Add, trace.ActionType);
        using var json = JsonDocument.Parse(trace.Value);
        Assert.Equal("Traced entity", json.RootElement.GetProperty(nameProperty).GetString());
    }

    [Theory]
    [InlineData(false, "TestRecordId", "TestRecord", "Detail")]
    [InlineData(true, "testRecordId", "testRecord", "detail")]
    public async Task AddAsync_OmitsEntityReferencesAndKeepsForeignKeys(
        bool customizeOptions, string foreignKeyProperty, string parentProperty, string detailProperty)
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var context = database.CreateContext();
        var parent = new TestRecord { Name = "Parent" };
        var detail1 = new TestDetail { Description = "Detail1" };
        var detail2 = new TestDetail { Description = "Detail2" };
        var detail3 = new TestDetail { Description = "Detail1" };
        context.AddRange(parent, detail1, detail2, detail3);
        await context.SaveChangesAsync();

        var unitOfWork = new UnitOfWork(context, database.Mapper)
        {
            CurrentUserId = Guid.NewGuid(),
            CurrentUserName = "Ada"
        };
        if (customizeOptions)
            unitOfWork.Trace.SerializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var repository = new Repository<TestChild, int>(unitOfWork, database.Mapper);
        var child = new TestChild
        {
            TestRecord = parent,
            Detail = [detail1, detail2, detail3]
        };

        await repository.AddAsync(child);
        await unitOfWork.SaveChangesAsync();

        var trace = await context.Traces.SingleAsync();
        using var json = JsonDocument.Parse(trace.Value);
        Assert.Equal(parent.Id, json.RootElement.GetProperty(foreignKeyProperty).GetInt32());
        Assert.False(json.RootElement.TryGetProperty(parentProperty, out _));
        Assert.False(json.RootElement.TryGetProperty(detailProperty, out _));
        Assert.Same(parent, child.TestRecord);
        Assert.Equal(new[] { detail1, detail2, detail3 }, child.Detail);
    }

    [Fact]
    public async Task GetEntityTraceAsync_FiltersAndOrdersByActionDate()
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var context = database.CreateContext();
        var first = CreateTrace("TestRecord", "42", new DateTime(2026, 1, 1));
        var second = CreateTrace("TestRecord", "42", new DateTime(2026, 1, 2));
        var unrelated = CreateTrace("OtherRecord", "42", new DateTime(2025, 1, 1));
        context.Traces.AddRange(second, unrelated, first);
        await context.SaveChangesAsync();
        var unitOfWork = new UnitOfWork(context, database.Mapper);

        var traceRepository = Assert.IsType<TraceRepository>(unitOfWork.Trace);
        var traces = await traceRepository.GetEntityTraceAsync("TestRecord", "42");

        Assert.Equal(new[] { first.ActionDate, second.ActionDate }, traces.Select(trace => trace.ActionDate));
    }

    private static Trace CreateTrace(string tableName, string tableId, DateTime actionDate)
    {
        return new Trace
        {
            TableName = tableName,
            TableId = tableId,
            UserId = Guid.NewGuid(),
            UserName = "Test user",
            ActionDate = actionDate,
            ActionType = ActionTypes.Add,
            Value = "{}"
        };
    }
}
