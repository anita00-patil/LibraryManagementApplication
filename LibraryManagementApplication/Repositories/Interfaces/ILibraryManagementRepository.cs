using System.Linq.Expressions;

namespace LibraryManagementApplication.Repositories.Interfaces
{
    public interface ILibraryManagementRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> GetAllWithIncludesAsync(
        params Expression<Func<T, object>>[] includes);

        Task<T?> GetByIdAsync(int id);

        Task<T?> GetByIdWithIncludesAsync(
       int id,
       params Expression<Func<T, object>>[] includes);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task<bool> ExistsAsync(int id);
        Task SaveChangesAsync();
    }
}
