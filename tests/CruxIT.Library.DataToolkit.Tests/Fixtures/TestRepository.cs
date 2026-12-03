using AutoMapper;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxIT.Library.DataToolkit.Tests.TestData;

namespace CruxIT.Library.DataToolkit.Tests.Fixtures;

internal sealed class TestRepository<TEntity> : Repository<TEntity, int>
    where TEntity : class, IEntityBase<int>
{
    public UnitOfWork UnitOfWork { get; }

    public TestRepository(UnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper)
    {
        UnitOfWork = unitOfWork;
        UseTrace = false;
    }
}
