using Demo.BLL.Models;
using Demo.DAL.Models;

namespace Demo.BLL.Interfaces
{
    public interface IProductService
    {
        Task<Result<PaginatedList<Product>>> GetAllAsync(string? searchValue, int? categoryId, int pageIndex, int pageSize);
        Task<Result<Product>> GetByIdAsync(int id);
        Task<Result<Product>> CreateAsync(Product product);
        Task<Result<Product>> UpdateAsync(Product product);
        Task<Result<Product>> DeleteAsync(int id);
    }
}
