using Demo.BLL.Interfaces;
using Demo.BLL.Models;
using Demo.DAL.Models;

namespace Demo.BLL.Services
{
    public class ProductService(IUnitOfWork unitOfWork) : IProductService
    {
        #region Product Search, Filtering, and Pagination
        public async Task<Result<PaginatedList<Product>>> GetAllAsync(string? searchValue, int? categoryId, int pageIndex, int pageSize)
        {
            var products = await unitOfWork.Products.GetAllWithCategoryAsync();
            if (!string.IsNullOrWhiteSpace(searchValue))
                products = products.Where(product => product.Name.Contains(searchValue.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            if (categoryId.HasValue)
                products = products.Where(product => product.CategoryId == categoryId.Value).ToList();

            return Result<PaginatedList<Product>>.Success(PaginatedList<Product>.Create(products, pageIndex, pageSize));
        }
        #endregion

        #region Product Read and Create
        public async Task<Result<Product>> GetByIdAsync(int id)
        {
            var product = await unitOfWork.Products.GetWithCategoryAsync(id);
            return product is null
                ? Result<Product>.Failure("Product is not found.")
                : Result<Product>.Success(product);
        }

        public async Task<Result<Product>> CreateAsync(Product product)
        {
            var category = await unitOfWork.Categories.GetAsync(product.CategoryId);
            if (category is null)
                return Result<Product>.Failure("Select an existing category.");

            product.Category = category;
            await unitOfWork.Products.CreateAsync(product);
            await unitOfWork.SaveChangesAsync();
            return Result<Product>.Success(product);
        }
        #endregion

        #region Product Update and Soft Delete
        public async Task<Result<Product>> UpdateAsync(Product product)
        {
            var existing = await unitOfWork.Products.GetWithCategoryAsync(product.Id);
            if (existing is null)
                return Result<Product>.Failure("Product is not found.");

            var category = await unitOfWork.Categories.GetAsync(product.CategoryId);
            if (category is null)
                return Result<Product>.Failure("Select an existing category.");

            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.CategoryId = product.CategoryId;
            existing.Category = category;
            existing.ImageName = product.ImageName;
            await unitOfWork.SaveChangesAsync();
            return Result<Product>.Success(existing);
        }

        public async Task<Result<Product>> DeleteAsync(int id)
        {
            var existing = await unitOfWork.Products.GetWithCategoryAsync(id);
            if (existing is null)
                return Result<Product>.Failure("Product is not found.");

            unitOfWork.Products.Delete(existing);
            await unitOfWork.SaveChangesAsync();
            return Result<Product>.Success(existing);
        }
        #endregion
    }
}
