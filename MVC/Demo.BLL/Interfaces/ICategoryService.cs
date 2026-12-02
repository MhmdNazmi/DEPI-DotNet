using Demo.BLL.Models;
using Demo.DAL.Models;

namespace Demo.BLL.Interfaces
{
    public interface ICategoryService
    {
        Task<Result<PaginatedList<Category>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize);
        Task<Result<Category>> GetByIdAsync(int id);
        Task<Result<Category>> CreateAsync(Category category);
        Task<Result<Category>> UpdateAsync(Category category);
        Task<Result<Category>> DeleteAsync(int id);
    }
}
