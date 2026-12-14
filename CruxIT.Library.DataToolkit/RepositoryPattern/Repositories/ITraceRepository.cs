using CruxIT.Library.DataToolkit.EntityFramework;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.EntityFramework.Entities;
using CruxIT.Library.DataToolkit.EntityFramework.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CruxIT.Library.DataToolkit.RepositoryPattern.Repositories
{
    public interface ITraceRepository : IRepository<Trace, long>
    {
        /// <summary>Gets or sets the options for trace values. Null uses the repository defaults.</summary>
        JsonSerializerOptions? SerializerOptions { get; set; }

        void Add<TEntity, TKey>(TEntity entity, ActionTypes actionType, CancellationToken cancellationToken = default)
            where TEntity : IEntityBase<TKey>
            where TKey : IEquatable<TKey>;
    }

    //public interface ITraceRepository<TDbContext> : ITraceRepository
    //    where TDbContext : CxDbContext, new()
    //{
    //    void Add<TEntity, TKey>(TEntity entity, ActionTypes actionType)
    //        where TEntity : IEntityBase<TKey>
    //        where TKey : IEquatable<TKey>;
    //}
}
