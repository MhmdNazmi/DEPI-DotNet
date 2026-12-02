using Demo.BLL.Interfaces;
using Demo.BLL.Models;
using Demo.DAL.Models;

namespace Demo.BLL.Services
{
    public class CategoryService(IUnitOfWork unitOfWork) : ICategoryService
    {
        #region Category Search and Pagination
        public async Task<Result<PaginatedList<Category>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
        {
            var categories = await unitOfWork.Categories.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(searchValue))
                categories = categories.Where(category => category.Name.Contains(searchValue.Trim(), StringComparison.OrdinalIgnoreCase));

            return Result<PaginatedList<Category>>.Success(PaginatedList<Category>.Create(categories, pageIndex, pageSize));
        }
        #endregion

        #region Category Read and Create
        public async Task<Result<Category>> GetByIdAsync(int id)
        {
            var category = await unitOfWork.Categories.GetAsync(id);
            return category is null
                ? Result<Category>.Failure("Category is not found.")
                : Result<Category>.Success(category);
        }

        public async Task<Result<Category>> CreateAsync(Category category)
        {
            await unitOfWork.Categories.CreateAsync(category);
            await unitOfWork.SaveChangesAsync();
            return Result<Category>.Success(category);
        }
        #endregion

        #region Category Update and Soft Delete
        public async Task<Result<Category>> UpdateAsync(Category category)
        {
            var existing = await unitOfWork.Categories.GetAsync(category.Id);
            if (existing is null)
                return Result<Category>.Failure("Category is not found.");

            existing.Name = category.Name;
            await unitOfWork.SaveChangesAsync();
            return Result<Category>.Success(existing);
        }

        public async Task<Result<Category>> DeleteAsync(int id)
        {
            var existing = await unitOfWork.Categories.GetAsync(id);
            if (existing is null)
                return Result<Category>.Failure("Category is not found.");

            unitOfWork.Categories.Delete(existing);
            await unitOfWork.SaveChangesAsync();
            return Result<Category>.Success(existing);
        }
        #endregion
    }
}
