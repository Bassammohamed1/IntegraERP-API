using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Data;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;
using System.Text.Json;

namespace InfrastructureLayer.Repository
{
    public class Repository<T>(AppDbContext context) : IRepository<T> where T : class
    {
        private readonly AppDbContext _context = context;
        private readonly DbSet<T> _entity = context.Set<T>();

        public async Task<T> Get(int id)
        {
            return await _entity.FindAsync(id);
        }

        public async Task<T> Get(int id, string dependencyName)
        {
            return await _entity.Include(dependencyName)
                .FirstOrDefaultAsync(x => EF.Property<int>(x, "ID") == id);
        }

        public async Task<T> GetByPredicate(Expression<Func<T, bool>> match)
        {
            return await _entity.FirstOrDefaultAsync(match);
        }

        public async Task<T> GetByPredicate(Expression<Func<T, bool>> match, string dependencyName)
        {
            return await _entity.Include(dependencyName).FirstOrDefaultAsync(match);
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _entity.ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAll(string dependencyName)
        {
            return await _entity.Include(dependencyName).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAll(int pageNumber, int pageSize, IEnumerable<Filter> filters, string? sortBy, string? sortDirection)
        {
            IQueryable<T> query = _context.Set<T>();

            if (filters.Any())
            {
                foreach (var filter in filters)
                {
                    var parameter = Expression.Parameter(typeof(T), "x");

                    var filterColumn = GetProperty<T>(_context, filter.FilterName);

                    var member = Expression.Property(parameter, filterColumn.Name);

                    var filterColumnType = Nullable.GetUnderlyingType(filterColumn.ClrType)
                                       ?? filterColumn.ClrType;

                    var value = filter.FilterValue is JsonElement element
                        ? JsonSerializer.Deserialize(element.GetRawText(), filterColumnType)
                        : Convert.ChangeType(filter.FilterValue, filterColumnType);

                    Expression body;

                    if (filterColumnType == typeof(string))
                    {
                        body = Expression.AndAlso(
                            Expression.NotEqual(member, Expression.Constant(null, typeof(string))),
                            Expression.Call(
                                member,
                                typeof(string).GetMethod(
                                    nameof(string.Contains),
                                    new[] { typeof(string) }
                                )!,
                                Expression.Constant(value, typeof(string))
                            )
                        );
                    }
                    else
                    {
                        body = Expression.Equal(
                            member,
                            Expression.Constant(value, filterColumn.ClrType)
                        );
                    }

                    var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);

                    query = query.Where(lambda);
                }
            }

            if (!string.IsNullOrEmpty(sortBy))
            {
                var sortColumn = GetProperty<T>(_context, sortBy);

                if (sortColumn is not null)
                {
                    query = sortDirection?.ToLower() switch
                    {
                        "asc" => query.OrderBy(x => EF.Property<object>(x, sortColumn.Name)),
                        "des" => query.OrderByDescending(x => EF.Property<object>(x, sortColumn.Name)),
                        _ => query
                    };
                }
            }

            if (pageNumber > 0 && pageSize > 0)
                return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

            return query;
        }

        public async Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match)
        {
            return await _entity.Where(match).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match, string dependencyName)
        {
            return await _entity.Include(dependencyName).Where(match).ToListAsync();
        }

        public async Task<T> Add(T entity)
        {
            await _entity.AddAsync(entity);
            return entity;
        }

        public async Task<IEnumerable<T>> Add(IEnumerable<T> entities)
        {
            await _entity.AddRangeAsync(entities);
            return entities;
        }

        public T Update(T entity)
        {
            _entity.Update(entity);
            return entity;
        }

        public T Delete(T entity)
        {
            _entity.Remove(entity);

            return entity;
        }

        public IEnumerable<T> Delete(IEnumerable<T> entities)
        {
            _entity.RemoveRange(entities);

            return entities;
        }

        private static IProperty? GetProperty<TEntity>(DbContext context, string columnName)
        {
            return context.Model
                .FindEntityType(typeof(TEntity))?
                .GetProperties()
                .FirstOrDefault(p =>
                string.Equals(p.Name, columnName, StringComparison.OrdinalIgnoreCase));
        }
    }
}