using CruxIT.Library.DataToolkit.EntityFramework;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace CruxIT.Library.DataToolkit.RepositoryPattern.Repositories
{
    public static class IQueryableRepositoryExtensions
    {
        public static IQueryableRepository<TEntity, TKey> Where<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.Where(predicate);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> IgnoreQueryFilters<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.IgnoreQueryFilters();
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> AsNoTracking<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.AsNoTracking();
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> AsTracking<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.AsTracking();
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> OrderBy<TKey, TEntity, TOrderKey>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, TOrderKey>> keySelector)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.OrderBy(keySelector);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> OrderByDescending<TKey, TEntity, TOrderKey>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, TOrderKey>> keySelector)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.OrderByDescending(keySelector);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> Reverse<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.Reverse();
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> Skip<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, int count)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.Skip(count);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> SkipLast<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, int count)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.SkipLast(count);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> SkipLast<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.SkipWhile(predicate);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> Take<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, int count)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.Take(count);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> TakeLast<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, int count)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.TakeLast(count);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> TakeLast<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, bool>> predicate)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities.TakeWhile(predicate);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> Distinct<TKey, TEntity>(this IQueryableRepository<TEntity, TKey> repository, IEqualityComparer<TEntity>? comparer = null)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = comparer is null
                ? repository.Entities.Distinct()
                : repository.Entities.Distinct(comparer);
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IQueryableRepository<TEntity, TKey> DistinctBy<TKey, TEntity, TDistinctKey>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, TDistinctKey>> keySelector)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IQueryable<TEntity> query = repository.Entities
                .GroupBy(keySelector)
                .Select(group => group.First());
            return new QueryableRepository<TEntity, TKey>(repository.Mapper, query);
        }

        public static IIncludableRepository<TEntity, TKey, TProperty> Include<TKey, TEntity, TProperty>(this IQueryableRepository<TEntity, TKey> repository, Expression<Func<TEntity, TProperty>> navigationPropertyPath)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IIncludableQueryable<TEntity, TProperty> query = repository.Entities.Include(navigationPropertyPath);

            return new IncludableRepository<TEntity, TKey, TProperty>(repository.Mapper, query);

        }

        public static IIncludableRepository<TEntity, TKey, TProperty> ThenInclude<TKey, TEntity, TPreviousProperty, TProperty>(this IIncludableRepository<TEntity, TKey, TPreviousProperty> repository, Expression<Func<TPreviousProperty, TProperty>> navigationPropertyPath)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IIncludableQueryable<TEntity, TProperty> query = repository.Entities.ThenInclude(navigationPropertyPath);

            return new IncludableRepository<TEntity, TKey, TProperty>(repository.Mapper, query);
        }

        public static IIncludableRepository<TEntity, TKey, TProperty> ThenInclude<TKey, TEntity, TPreviousProperty, TProperty>
            (this IIncludableRepository<TEntity, TKey, IEnumerable<TPreviousProperty>> repository, Expression<Func<TPreviousProperty, TProperty>> navigationPropertyPath)
            where TEntity : class, IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            IIncludableQueryable<TEntity, TProperty> query = repository.Entities.ThenInclude(navigationPropertyPath);

            return new IncludableRepository<TEntity, TKey, TProperty>(repository.Mapper, query);
        }
    }
}
