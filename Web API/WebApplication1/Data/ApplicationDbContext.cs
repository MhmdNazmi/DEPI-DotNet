using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApplication1.Data.Configurations;
using WebApplication1.Entities;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //    => optionsBuilder.UseSqlServer("server=.; Database = DEPI_Online_S4_WebAPI_1; Trusted_Connection = true; TrustServerCertificate = true;");

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new ProductConfigurations());
            //modelBuilder.ApplyConfiguration(new CategoryConfigurations());

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            //modelBuilder.Entity<Product>().HasQueryFilter(p => !p.IsDeleted);

            //modelBuilder.Entity<Category>()
            //    .HasData(
            //        new Category { Id = 1, Name = "Mobile Phone"},
            //        new Category { Id = 2, Name = "Laptop"}
            //    );

        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
