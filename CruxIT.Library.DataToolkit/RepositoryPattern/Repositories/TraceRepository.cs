using AutoMapper;
using CruxIT.Library.DataToolkit.EntityFramework;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.EntityFramework.Entities;
using CruxIT.Library.DataToolkit.EntityFramework.Enums;
using CruxIT.Library.Jsons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CruxIT.Library.DataToolkit.RepositoryPattern.Repositories
{
    public class TraceRepository : Repository<Trace, long>, ITraceRepository
    {
        private static readonly JsonSerializerOptions DefaultSerializerOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            PropertyNamingPolicy = null,
            WriteIndented = true
        };

        private int _numberOfTrace = 0;
        private int _numberOfExecutingTrace = 0;
        private bool _traceIsSaved = false;
        private readonly IUnitOfWork _unitOfWork;

        /// <inheritdoc />
        public JsonSerializerOptions? SerializerOptions { get; set; }

        public TraceRepository(IUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
            UseTrace = false;
            _unitOfWork = unitOfWork;
            SerializerOptions = new JsonSerializerOptions(DefaultSerializerOptions);
        }

        public override sealed Task<Trace> UpdateAsync(Trace entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public override sealed Task RemoveAsync(Trace entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public override sealed Task<Trace> AddAsync(Trace entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public virtual void Add<TEntity, TKey>(TEntity entity, ActionTypes actionType, CancellationToken cancellationToken = default)
            where TEntity : IEntityBase<TKey>
            where TKey : IEquatable<TKey>
        {
            _numberOfTrace++;

            _unitOfWork.SavedChangesAsync += async (s, e) =>
            {
                if (!_traceIsSaved)
                {
                    if (_unitOfWork.CurrentUserId != null)
                    {
                        var options = new JsonSerializerOptions(SerializerOptions ?? DefaultSerializerOptions);
                        for (var index = options.Converters.Count - 1; index >= 0; index--)
                            if (options.Converters[index] is SimpleTypeConverter<TEntity>)
                                options.Converters.RemoveAt(index);

                        options.Converters.Insert(0, new SimpleTypeConverter<TEntity>(IsEntityReference));

                        Trace trace = new()
                        {
                            ActionType = actionType,
                            TableId = entity.Id.ToString()!,
                            TableName = entity.GetType().Name,
                            UserId = _unitOfWork.CurrentUserId ?? Guid.Empty,
                            UserName = _unitOfWork.CurrentUserName!,
                            ActionDate = DateTime.UtcNow,
                            Browser = _unitOfWork.Browser,
                            Device = _unitOfWork.Device,
                            IpAdress = _unitOfWork.IpAdress,
                            OS = _unitOfWork.OS,
                            Value = JsonSerializer.Serialize(entity, options)
                        };
                        await base.AddAsync(trace, cancellationToken);
                    }
                    _numberOfExecutingTrace++;
                    if (_numberOfTrace == _numberOfExecutingTrace)
                    {
                        _traceIsSaved = true;
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                }
            };
        }

        private static bool IsEntityReference(Type propertyType)
        {
            return typeof(IEntityBase).IsAssignableFrom(propertyType)
                || propertyType.GetInterfaces().Append(propertyType).Any(type =>
                    type.IsGenericType
                    && type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
                    && typeof(IEntityBase).IsAssignableFrom(type.GetGenericArguments()[0]));
        }

        public virtual async Task<List<Trace>> GetEntityTraceAsync(string tableName, string tableId, CancellationToken cancellationToken = default)
        {
            return await this.OrderBy(o => o.ActionDate).GetAllAsync(c => c.TableName == tableName && c.TableId == tableId, cancellationToken);
        }
    }
}
