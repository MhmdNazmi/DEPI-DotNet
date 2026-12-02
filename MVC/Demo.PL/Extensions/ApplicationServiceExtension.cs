using Demo.BLL.Implementations;
using Demo.BLL.Interfaces;
using Demo.BLL.Services;
using Demo.DAL.Data;
using Demo.DAL.Data.Interceptors;
using Demo.DAL.Models;
using Demo.PL.Filters;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Demo.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region MVC, Authentication, and Database
            services.AddControllersWithViews(options => options.Filters.AddService<ActionTimingFilter>());
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                options.AddInterceptors(new CreatedAtInterceptor(), new ModifiedAtInterceptor(), new SoftDeleteInterceptor());
            });

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();
            #endregion

            #region Repositories, Services, and Filters
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ActionTimingFilter>();
            #endregion

            #region AutoMapper and CORS
            services.AddAutoMapper(config => config.AddMaps(Assembly.GetEntryAssembly()));

            var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            services.AddCors(options => options.AddPolicy("ConfiguredOrigins", policy =>
            {
                if (origins.Length > 0)
                    policy.WithOrigins(origins);
                policy.AllowAnyHeader().AllowAnyMethod();
            }));
            #endregion

            return services;
        }
    }
}
