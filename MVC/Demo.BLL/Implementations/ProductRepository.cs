using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using Demo.DAL.Models;

namespace Demo.BLL.Implementations
{
    public class ProductRepository(ApplicationDbContext dbContext)
        : GenericRepository<Product>(dbContext), IProductRepository
    {
        #region Product Navigation Queries
        public async Task<Product?> GetWithCategoryAsync(int id)
            => await DbSet.Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id);

        public async Task<IEnumerable<Product>> GetAllWithCategoryAsync()
            => await DbSet.AsNoTracking()
                .Include(product => product.Category)
                .OrderBy(product => product.Name)
                .ToListAsync();
        #endregion
    }
}
