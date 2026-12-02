using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Entities;
using WebApplication1.Results;

namespace WebApplication1.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CategoryRepository(ApplicationDbContext dbContext) => _dbContext = dbContext;

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await _dbContext.Categories.AsNoTracking().ToListAsync();

        public async Task<PaginatedList<Category>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 20);

            IQueryable<Category> query = _dbContext.Categories.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(category => category.Name.Contains(searchTerm));

            var totalCount = await query.CountAsync();
            var categories = await query.OrderBy(category => category.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<Category>
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                TotalRecords = totalCount,
                TotalPage = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = categories
            };
        }

        public async Task<Category?> GetByIdAsync(int id)
            => await _dbContext.Categories.FindAsync(id);

        public async Task<Category> CreateAsync(Category category)
        {
            await _dbContext.Categories.AddAsync(category);
            await _dbContext.SaveChangesAsync();
            return category;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            var existing = await GetByIdAsync(category.Id);
            if (existing is null)
                return false;

            existing.Name = category.Name;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await GetByIdAsync(id);
            if (category is null)
                return false;

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
