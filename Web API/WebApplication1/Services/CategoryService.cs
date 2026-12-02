using AutoMapper;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Repositories;
using WebApplication1.Results;

namespace WebApplication1.Services
{
    public class CategoryService(
        IGenericRepositroy<Category> repository,
        ICategoryRepository categoryRepository,
        IMapper mapper) : ICategoryService
    {
        public async Task<Category> CreateAsync(Category entity)
            => await repository.CreateAsync(entity);

        public async Task<bool> DeleteAsync(int id)
            => await repository.DeleteAsync(id);

        public async Task<IEnumerable<Category>> GetAllAsync()
            => await repository.GetAllAsync();

        public async Task<PaginatedList<GetCategoryReponse>> GetPageAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var page = await categoryRepository.GetAllAsync(pageNumber, pageSize, searchTerm);
            return new PaginatedList<GetCategoryReponse>
            {
                PageNumber = page.PageNumber,
                PageSize = page.PageSize,
                TotalRecords = page.TotalRecords,
                TotalPage = page.TotalPage,
                Data = mapper.Map<IEnumerable<GetCategoryReponse>>(page.Data)
            };
        }

        public async Task<GenericResult<GetCategoryReponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);
            if (entity is null)
                return GenericResult<GetCategoryReponse>.Failure($"Category with Id = {id} is not found.");

            return GenericResult<GetCategoryReponse>.Success(mapper.Map<GetCategoryReponse>(entity));
        }

        public async Task<bool> UpdateAsync(Category entity)
            => await repository.UpdateAsync(entity);
    }
}
