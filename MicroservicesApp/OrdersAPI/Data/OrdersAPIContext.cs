
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Models;

namespace OrdersAPI.Data
{
    public class OrdersAPIContext : DbContext
    {
        public OrdersAPIContext(
            DbContextOptions<OrdersAPIContext> options)
            : base(options)
        {
        }

        public DbSet<Orders> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
