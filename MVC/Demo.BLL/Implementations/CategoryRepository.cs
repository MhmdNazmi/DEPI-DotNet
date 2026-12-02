using Demo.BLL.Interfaces;
using Demo.DAL.Data;
using Demo.DAL.Models;

namespace Demo.BLL.Implementations
{
    public class CategoryRepository(ApplicationDbContext dbContext)
        : GenericRepository<Category>(dbContext), ICategoryRepository
    {
    }
}
