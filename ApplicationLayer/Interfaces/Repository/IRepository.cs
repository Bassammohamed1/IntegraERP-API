using DomainLayer.Statics.FilteringAndSorting;
using System.Linq.Expressions;

namespace InfrastructureLayer.Repository.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> Get(int id);
        Task<T> Get(int id, string dependencyName);
        Task<T> GetByPredicate(Expression<Func<T, bool>> match);
        Task<T> GetByPredicate(Expression<Func<T, bool>> match, string dependencyName);
        Task<IEnumerable<T>> GetAll();
        Task<IEnumerable<T>> GetAll(string dependencyName);
        Task<IEnumerable<T>> GetAll(int pageNumber, int pageSize, IEnumerable<Filter> filters, string? sortBy, string? sortDirection);
        Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match);
        Task<IEnumerable<T>> GetAllByPredicate(Expression<Func<T, bool>> match, string dependencyName);
        Task<T> Add(T entity);
        Task<IEnumerable<T>> Add(IEnumerable<T> entities);
        T Update(T entity);
        T Delete(T entity);
        IEnumerable<T> Delete(IEnumerable<T> entities);
    }
}