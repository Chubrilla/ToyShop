using Microsoft.EntityFrameworkCore;
using ToyShop.Models;
namespace ToyShop.Data
{
    public class ToyShopContext : DbContext
    {
        public ToyShopContext(DbContextOptions<ToyShopContext> options) : base(options)
        { }

        public DbSet<Toy> Toys {get; set;}
        public DbSet<Client> Clients {get; set;}
        public DbSet<Order> Orders {get; set;}
        public DbSet<User> Users {get; set;}
    }
}
