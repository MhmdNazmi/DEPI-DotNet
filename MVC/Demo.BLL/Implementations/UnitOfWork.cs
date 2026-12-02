using Demo.BLL.Interfaces;
using Demo.DAL.Data;

namespace Demo.BLL.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Lazy<ICategoryRepository> _categories;
        private readonly Lazy<IProductRepository> _products;

        #region Store Repositories
        public ICategoryRepository Categories => _categories.Value;
        public IProductRepository Products => _products.Value;
        #endregion

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _categories = new Lazy<ICategoryRepository>(() => new CategoryRepository(_dbContext));
            _products = new Lazy<IProductRepository>(() => new ProductRepository(_dbContext));
        }

        #region Unit of Work Commit
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _dbContext.SaveChangesAsync(cancellationToken);
        #endregion
    }
}
