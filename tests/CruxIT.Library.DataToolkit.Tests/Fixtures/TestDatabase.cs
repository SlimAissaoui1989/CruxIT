using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxIT.Library.DataToolkit.Tests.TestData;
using CruxIT.Library.DataToolkit.Tests.TestData.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace CruxIT.Library.DataToolkit.Tests.Fixtures;

internal sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<TestDbContext> _options;

    private TestDatabase(SqliteConnection connection, DbContextOptions<TestDbContext> options)
    {
        _connection = connection;
        _options = options;
    }

    public static async Task<TestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(connection)
            .Options;
        var database = new TestDatabase(connection, options);

        await using var context = database.CreateContext();
        await context.Database.EnsureCreatedAsync();

        return database;
    }

    public IMapper Mapper { get; } = new MapperConfiguration(_ => { }, NullLoggerFactory.Instance).CreateMapper();

    public TestDbContext CreateContext() => new(_options);

    public QueryableRepository<TestRecord, int> CreateQueryableRepository(TestDbContext context)
    {
        var unitOfWork = new UnitOfWork(context, Mapper);
        return new QueryableRepository<TestRecord, int>(unitOfWork, Mapper);
    }

    public QueryableRepository<TEntity, int> CreateQueryableRepository<TEntity>(TestDbContext context)
        where TEntity : class, CruxIT.Library.DataToolkit.EntityFramework.BaseTypes.IEntityBase<int>
    {
        var unitOfWork = new UnitOfWork(context, Mapper);
        return new QueryableRepository<TEntity, int>(unitOfWork, Mapper);
    }

    public TestRepository<TEntity> CreateRepository<TEntity>(TestDbContext context)
        where TEntity : class, CruxIT.Library.DataToolkit.EntityFramework.BaseTypes.IEntityBase<int>
    {
        return new TestRepository<TEntity>(new UnitOfWork(context, Mapper), Mapper);
    }

    public ValueTask DisposeAsync() => _connection.DisposeAsync();
}
