using AutoMapper;
using CruxIT.Library.DataToolkit.EntityFramework;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Linq;

namespace CruxIT.Library.DataToolkit.RepositoryPattern.Repositories
{
    public class IncludableRepository<TEntity, TKey, TProperty> : QueryableRepository<TEntity, TKey>, IIncludableRepository<TEntity, TKey, TProperty>
        where TEntity : class, IEntityBase<TKey>
        where TKey : IEquatable<TKey>
    {
        public new IIncludableQueryable<TEntity, TProperty> Entities
        {
            get => (IIncludableQueryable<TEntity, TProperty>)base.Entities;
        }

        internal IncludableRepository(IMapper mapper, IIncludableQueryable<TEntity, TProperty> entities)
            : base(mapper, entities)
        {
        }
    }
}
