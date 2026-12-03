using CruxIT.Library.DataToolkit.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace CruxIT.Library.API.Tests.Fixtures;

internal sealed class TestDbContext : CxDbContext
{
    public TestDbContext() { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=:memory:");
        base.OnConfiguring(optionsBuilder);
    }
}
