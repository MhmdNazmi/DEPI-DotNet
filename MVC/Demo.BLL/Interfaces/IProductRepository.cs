using Demo.DAL.Models;

namespace Demo.BLL.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetWithCategoryAsync(int id);
        Task<IEnumerable<Product>> GetAllWithCategoryAsync();
    }
}
