using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos.CategoryDtos;
using WebApplication1.Entities;
using WebApplication1.Results;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController(ICategoryService service, IMapper mapper) : ControllerBase
    {
        #region Session 01 - Asynchronous CRUD
        [HttpGet]
        [ProducesResponseType(typeof(GenericResult<IEnumerable<GetCategoryReponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var categories = await service.GetAllAsync();
            var response = mapper.Map<IEnumerable<GetCategoryReponse>>(categories);
            return Ok(GenericResult<IEnumerable<GetCategoryReponse>>.Success(response));
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPage(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null)
        {
            var page = await service.GetPageAsync(pageNumber, pageSize, searchTerm);
            return Ok(GenericResult<PaginatedList<GetCategoryReponse>>.Success(page));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(GenericResult<GetCategoryReponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(GenericResult<GetCategoryReponse>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(GenericResult<GetCategoryReponse>), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var category = await service.CreateAsync(new Category { Name = request.Name });
            var response = mapper.Map<GetCategoryReponse>(category);
            var result = GenericResult<GetCategoryReponse>.Success(response);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateCategoryRequest request)
        {
            var updated = await service.UpdateAsync(new Category { Id = id, Name = request.Name });
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
        #endregion
    }
}
