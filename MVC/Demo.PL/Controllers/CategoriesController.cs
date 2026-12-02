using AutoMapper;
using Demo.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class CategoriesController(ICategoryService categoryService, IMapper mapper) : Controller
    {
        private const int PageSize = 10;

        #region Category List, Search, and Pagination
        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
        {
            var result = await categoryService.GetAllAsync(searchValue, pageIndex, PageSize);
            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            var items = mapper.Map<IEnumerable<CategoryViewModel>>(result.Data);
            var page = PaginatedList<CategoryViewModel>.Create(items, result.Data.TotalCount, result.Data.PageIndex, PageSize);
            ViewBag.SearchValue = searchValue;
            return View(page);
        }
        #endregion

        #region Category Creation
        [HttpGet]
        public IActionResult Create() => View(new CategoryViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await categoryService.CreateAsync(mapper.Map<Category>(model));
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "The category could not be saved.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Category Details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            var model = await LoadCategoryAsync(id);
            return model is null ? NotFound() : View(model);
        }
        #endregion

        #region Category Update
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var model = await LoadCategoryAsync(id);
            return model is null ? NotFound() : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryViewModel model)
        {
            if (id != model.Id)
                return BadRequest();
            if (!ModelState.IsValid)
                return View(model);

            var result = await categoryService.UpdateAsync(mapper.Map<Category>(model));
            if (!result.Succeeded)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Category Soft Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            var model = await LoadCategoryAsync(id);
            return model is null ? NotFound() : View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            var result = await categoryService.DeleteAsync(id);
            if (!result.Succeeded)
                return NotFound();
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Category View Helper
        private async Task<CategoryViewModel?> LoadCategoryAsync(int? id)
        {
            if (!id.HasValue)
                return null;
            var result = await categoryService.GetByIdAsync(id.Value);
            return result.Succeeded && result.Data is not null
                ? mapper.Map<CategoryViewModel>(result.Data)
                : null;
        }
        #endregion
    }
}
