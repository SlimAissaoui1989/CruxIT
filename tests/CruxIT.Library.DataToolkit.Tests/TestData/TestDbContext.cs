using CruxIT.Library.DataToolkit.EntityFramework;
using CruxIT.Library.DataToolkit.Tests.TestData.Entities;
using Microsoft.EntityFrameworkCore;

namespace CruxIT.Library.DataToolkit.Tests.TestData;

internal sealed class TestDbContext : CxDbContext
{
    public TestDbContext() { }

    public TestDbContext(DbContextOptions<TestDbContext> options)
        : base(options) { }

    public DbSet<TestRecord> Records { get; set; }
    public DbSet<TestPlainRecord> PlainRecords { get; set; }
    public DbSet<TestDateTimeRecord> DateTimeRecords { get; set; }
    public DbSet<TestChild> Children { get; set; }
}
