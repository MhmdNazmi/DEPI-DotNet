using Demo.DAL.Data;
using Demo.DAL.Data.Seeding;
using Demo.PL.Extensions;
using Demo.PL.Middlewares;
using Microsoft.EntityFrameworkCore;

namespace Demo.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region MVC, Database, and Services
            builder.Services.AddServices(builder.Configuration);
            #endregion

            var app = builder.Build();

            #region Database Creation and Store Seeding
            await using (var scope = app.Services.CreateAsyncScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();
                try
                {
                    var dbContext = services.GetRequiredService<ApplicationDbContext>();
                    await dbContext.Database.EnsureCreatedAsync();
                    await StoreContextSeeding.SeedAsync(dbContext, app.Environment.ContentRootPath);
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "The store database could not be prepared.");
                    throw;
                }
            }
            #endregion

            #region Error Handling, Middleware, and CORS
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/ServerError");
                app.UseHsts();
            }
            app.UseStatusCodePagesWithReExecute("/Home/StatusCodePage", "?code={0}");
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            app.UseCors("ConfiguredOrigins");
            app.UseAuthentication();
            app.UseAuthorization();
            #endregion

            #region MVC Routing
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            #endregion

            await app.RunAsync();
        }
    }
}

