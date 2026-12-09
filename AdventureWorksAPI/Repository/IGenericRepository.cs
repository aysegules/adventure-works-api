using System.Linq.Expressions;

namespace AdventureWorksAPI.Repository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

        Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, Expression<Func<T, object>> orderBy);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    }
}
