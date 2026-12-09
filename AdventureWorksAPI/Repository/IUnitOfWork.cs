using AdventureWorksAPI.Models;

namespace AdventureWorksAPI.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Product> Products { get; }
        Task<int> SaveChangesAsync();
    }
}
