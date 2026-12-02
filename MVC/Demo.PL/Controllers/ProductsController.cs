using AutoMapper;
using Demo.BLL.Interfaces;
using Demo.PL.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Demo.PL.Controllers
{
    [Authorize]
    public class ProductsController(
        IProductService productService,
        ICategoryService categoryService,
        IMapper mapper) : Controller
    {
        private const int PageSize = 10;

        #region Product List, Search, Filter, and Pagination
        [HttpGet]
        public async Task<IActionResult> Index(string? searchValue, int? categoryId, int pageIndex = 1)
        {
            var result = await productService.GetAllAsync(searchValue, categoryId, pageIndex, PageSize);
            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            var items = mapper.Map<IEnumerable<ProductViewModel>>(result.Data);
            var page = PaginatedList<ProductViewModel>.Create(items, result.Data.TotalCount, result.Data.PageIndex, PageSize);
            await PopulateCategoriesAsync(categoryId);
            ViewBag.SearchValue = searchValue;
            ViewBag.CategoryId = categoryId;
            return View(page);
        }
        #endregion

        #region Product Creation
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesAsync();
            return View(new ProductViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }

            if (!ValidateImage(model.Image))
            {
                AddImageError();
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }

            if (model.Image is not null)
                model.ImageName = DocumentSettings.UploadFile(model.Image, "Products");

            var result = await productService.CreateAsync(mapper.Map<Product>(model));
            if (!result.Succeeded)
            {
                if (model.ImageName is not null)
                    DocumentSettings.DeleteFile(model.ImageName, "Products");
                ModelState.AddModelError(string.Empty, result.Error ?? "The product could not be saved.");
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Product Details
        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            var model = await LoadProductAsync(id);
            return model is null ? NotFound() : View(model);
        }
        #endregion

        #region Product Update
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var model = await LoadProductAsync(id);
            if (model is null)
                return NotFound();
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var existingResult = await productService.GetByIdAsync(id);
            if (!existingResult.Succeeded || existingResult.Data is null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }

            if (!ValidateImage(model.Image))
            {
                AddImageError();
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }

            var oldImageName = existingResult.Data.ImageName;
            model.ImageName = oldImageName;
            string? uploadedImageName = null;
            if (model.Image is not null)
            {
                uploadedImageName = DocumentSettings.UploadFile(model.Image, "Products");
                model.ImageName = uploadedImageName;
            }

            var result = await productService.UpdateAsync(mapper.Map<Product>(model));
            if (!result.Succeeded)
            {
                if (uploadedImageName is not null)
                    DocumentSettings.DeleteFile(uploadedImageName, "Products");
                ModelState.AddModelError(string.Empty, result.Error ?? "The product could not be updated.");
                await PopulateCategoriesAsync(model.CategoryId);
                return View(model);
            }

            if (uploadedImageName is not null && oldImageName is not null)
                DocumentSettings.DeleteFile(oldImageName, "Products");

            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Product Soft Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            var model = await LoadProductAsync(id);
            return model is null ? NotFound() : View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            var result = await productService.DeleteAsync(id);
            if (!result.Succeeded || result.Data is null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(result.Data.ImageName))
                DocumentSettings.DeleteFile(result.Data.ImageName, "Products");
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Product View Helpers
        private async Task<ProductViewModel?> LoadProductAsync(int? id)
        {
            if (!id.HasValue)
                return null;
            var result = await productService.GetByIdAsync(id.Value);
            return result.Succeeded && result.Data is not null
                ? mapper.Map<ProductViewModel>(result.Data)
                : null;
        }

        private async Task PopulateCategoriesAsync(int? selectedCategoryId = null)
        {
            var result = await categoryService.GetAllAsync(null, 1, 50);
            var categories = result.Succeeded && result.Data is not null
                ? result.Data
                : PaginatedList<Category>.Create(Enumerable.Empty<Category>(), 1, 1);
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
        }

        private static bool ValidateImage(IFormFile? image)
            => image is null || DocumentSettings.IsValidImage(image);

        private void AddImageError()
            => ModelState.AddModelError(nameof(ProductViewModel.Image), "Choose a PNG, JPEG, GIF, or WEBP image under 5 MB.");
        #endregion
    }
}
