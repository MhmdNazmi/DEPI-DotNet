using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Dtos.ProductDtos;
using WebApplication1.Entities;
using WebApplication1.Filters;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<ProductsController> _logger;
        private readonly AutoMapper.IMapper _mapper;

        public ProductsController(ApplicationDbContext dbContext, ILogger<ProductsController> logger, AutoMapper.IMapper mapper)
        {
            _dbContext = dbContext;
            _logger = logger;
            _mapper = mapper;
        }

        #region Session 01 - Asynchronous CRUD
        [HttpGet]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? categoryId = null)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 20);

            IQueryable<Product> query = _dbContext.Products.AsNoTracking().Include(product => product.Category);
            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(product => product.Name.Contains(searchTerm));
            if (categoryId.HasValue)
                query = query.Where(product => product.CategoryId == categoryId.Value);

            var totalRecords = await query.CountAsync();
            var products = await query.OrderBy(product => product.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var page = new WebApplication1.Results.PaginatedList<GetProductResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPage = (int)Math.Ceiling(totalRecords / (double)pageSize),
                Data = _mapper.Map<List<GetProductResponse>>(products)
            };
            return Ok(WebApplication1.Results.GenericResult<WebApplication1.Results.PaginatedList<GetProductResponse>>.Success(page));
        }

        [HttpGet("{id:int}")]
        [ServiceFilter(typeof(ActionTimingFilter))]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _dbContext.Products.AsNoTracking()
                .Include(item => item.Category)
                .FirstOrDefaultAsync(item => item.Id == id);
            if (product is null)
            {
                _logger.LogWarning("Product with ID {ProductId} was not found.", id);
                return NotFound();
            }

            return Ok(_mapper.Map<GetProductResponse>(product));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var category = await _dbContext.Categories.FindAsync(request.CategoryId);
            if (category is null)
                return BadRequest($"Category with ID {request.CategoryId} does not exist.");

            var product = new Product
            {
                Name = request.Name,
                Price = request.Price,
                CategoryId = request.CategoryId,
                Category = category
            };
            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, _mapper.Map<GetProductResponse>(product));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductRequest request)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(item => item.Id == id);
            if (product is null)
                return NotFound();

            var category = await _dbContext.Categories.FindAsync(request.CategoryId);
            if (category is null)
                return BadRequest($"Category with ID {request.CategoryId} does not exist.");

            product.Name = request.Name;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;
            product.Category = category;
            await _dbContext.SaveChangesAsync();
            return Ok(_mapper.Map<GetProductResponse>(product));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(item => item.Id == id);
            if (product is null)
                return NotFound();

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        #endregion
    }
}
