using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Data.Interceptors;
using WebApplication1.Entities;
using WebApplication1.Filters;
using WebApplication1.Helper;
using WebApplication1.Middlewares;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Session 01
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{typeof(ApplicationServiceExtension).Assembly.GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });
            // Register DbContext as a Scoped Service in Inversion of Control (IoC)
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection"));
                options.AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor());
            }
            //options.UseSqlServer("server=.; Database = DEPI_Online_S4_WebAPI_1; Trusted_Connection = true; TrustServerCertificate = true;")

            );
            #endregion

            #region Session 02
            // Register AutoMapper as a services in Inversion of Control (IoC)
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
                cfg.AddProfile<CategoryProfile>();
            });
            #endregion

            #region Session 03
            // This registration is valid if CategoryRepository implements ICategoryRepository.
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            //services.AddScoped<CategoryRepository>();

            services.AddScoped(typeof(IGenericRepositroy<>), typeof(GenericRepository<>));
            services.AddScoped<ICategoryService, CategoryService>();
            #endregion

            #region Session 04
            services.AddTransient<RequestIdHeaderMiddleware>();

            services.AddScoped<ActionExecutionLoggingFilter>();
            services.AddScoped<ActionTimingFilter>();
            services.AddScoped<ExceptionHandlingFilter>();


            #region CORs
            var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            const string corsPolicyName = "ConfigurationOrigins";
            services.AddCors(options =>
                options.AddPolicy(corsPolicyName, policy =>
                {
                    if (corsOrigins.Length > 0)
                    {
                        policy.WithOrigins(corsOrigins);
                    }

                    // Credentioals stay disabled; only explicity configured origins receive brower access.
                    policy.AllowAnyHeader().AllowAnyMethod();

                }));
            #endregion

            #endregion

            #region Session 05 Authentication
            services.AddDbContext<AuthenticationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AuthenticationConnection")));

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AuthenticationDbContext>()
                .AddDefaultTokenProviders();


            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
             .AddJwtBearer(options =>
             {
                 options.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = true,
                     ValidateAudience = true,
                     ValidateLifetime = true,
                     ValidateIssuerSigningKey = true,

                     ValidIssuer = configuration["Jwt:Issuer"],
                     ValidAudience = configuration["Jwt:Audience"],
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                 };
             });


            services.AddScoped<IJwtService, JwtService>();
            #endregion

            return services;
        }
    }
}
