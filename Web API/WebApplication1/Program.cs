using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Extensions;
using WebApplication1.Middlewares;

namespace WebApplication1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Session 01 - Controllers and Database
            builder.Services.AddControllers();
            builder.Services.AddServices(builder.Configuration);
            #endregion

            var app = builder.Build();

            #region Session 02 - Migrations and Seeding
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();
                try
                {
                    var dbContext = services.GetRequiredService<ApplicationDbContext>();
                    await dbContext.Database.MigrateAsync();
                    await StoreContextSeeding.SeedAsync(dbContext);
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "An error occurred while preparing the store database.");
                }
            }
            #endregion

            #region Session 04 - Middleware and CORS
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            app.UseCors("ConfigurationOrigins");
            #endregion

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            #region Session 05 - Authentication
            app.UseAuthentication();
            app.UseAuthorization();
            #endregion

            app.MapControllers();
            await app.RunAsync();
        }
    }
}
