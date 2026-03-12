using Ecommerce.Model;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.ProductService.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions options) : base(options)
        {
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductModel>().HasData(new { Id = 1, Name = "shirt", Quantity = 20, Price = 20m });
            modelBuilder.Entity<ProductModel>().HasData(new { Id = 2, Name = "pant", Quantity = 60, Price = 10m });
            modelBuilder.Entity<ProductModel>().HasData(new { Id = 3, Name = "polo", Quantity = 40, Price = 40m });
        }
        public DbSet<ProductModel> Products { get; set; }
      
    }
}
