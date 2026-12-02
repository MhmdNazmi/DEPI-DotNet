using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Demo.DAL.Data.Seeding
{
    public static class StoreContextSeeding
    {
        public static async Task SeedAsync(ApplicationDbContext dbContext, string contentRootPath, CancellationToken cancellationToken = default)
        {
            #region Seed Categories
            if (!await dbContext.Categories.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                var path = Path.Combine(contentRootPath, "Data", "Seeding", "categories.json");
                var json = await File.ReadAllTextAsync(path, cancellationToken);
                var categories = JsonSerializer.Deserialize<List<Category>>(json, JsonOptions());
                if (categories is { Count: > 0 })
                    await dbContext.Categories.AddRangeAsync(categories, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            #endregion

            #region Seed Products
            if (!await dbContext.Products.IgnoreQueryFilters().AnyAsync(cancellationToken))
            {
                var path = Path.Combine(contentRootPath, "Data", "Seeding", "products.json");
                var json = await File.ReadAllTextAsync(path, cancellationToken);
                var products = JsonSerializer.Deserialize<List<Product>>(json, JsonOptions());
                if (products is { Count: > 0 })
                    await dbContext.Products.AddRangeAsync(products, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            #endregion
        }

        private static JsonSerializerOptions JsonOptions() => new() { PropertyNameCaseInsensitive = true };
    }
}
