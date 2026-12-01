
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Models;

namespace ProductsAPI.Data
{
    public class ProductsAPIContext : DbContext
    {
        public ProductsAPIContext(DbContextOptions<ProductsAPIContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Product { get; set; }
    }
}
