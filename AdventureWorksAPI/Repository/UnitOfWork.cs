using AdventureWorksAPI.Models;

namespace AdventureWorksAPI.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IGenericRepository<Product>? _products;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }
        public IGenericRepository<Product> Products => _products ??= new GenericRepository<Product>(_context);
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();

    }
}
