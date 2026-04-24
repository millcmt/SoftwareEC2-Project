

using Microsoft.EntityFrameworkCore;
using PrimeSoftSolutions.Models;

namespace PrimeSoftSolutions.Repositories.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<SoftwarePackage> SoftwarePackages { get; set; }
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<ShippingAddress> ShippingAddresses { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}
