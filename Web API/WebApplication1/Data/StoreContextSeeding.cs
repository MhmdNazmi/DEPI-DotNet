using System.Text.Json;
using WebApplication1.Entities;

namespace WebApplication1.Data
{
    public static class StoreContextSeeding
    {
        public async static Task SeedAsync(ApplicationDbContext dbContext)
        {
            if (!dbContext.Categories.Any())
            {
                var categoriesData = File.ReadAllText("H:\\DEPI\\New Round\\Online Students\\Web API\\WebApplication1\\WebApplication1\\Data\\Seeding\\Categories.json");
                var categories = JsonSerializer.Deserialize<List<Category>>(categoriesData);

                if (categories is null)
                    return;

                await dbContext.Categories.AddRangeAsync(categories);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
