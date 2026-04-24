using BnsBankingApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BnsBankingApp.Repositories
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<BankCustomer> BankCustomers => Set<BankCustomer>();
        public DbSet<BankCard> BankCards => Set<BankCard>();
        public DbSet<BankTransaction> BankTransactions => Set<BankTransaction>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<BankCustomer>()
                .HasIndex(x => x.AccountNumber)
                .IsUnique();

            builder.Entity<BankCard>()
                .HasIndex(x => x.CardNumber)
                .IsUnique();

            builder.Entity<BankCustomer>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<BankCard>()
                .HasOne(x => x.BankCustomer)
                .WithMany(x => x.Cards)
                .HasForeignKey(x => x.BankCustomerId);

            builder.Entity<BankTransaction>()
                .HasOne(x => x.BankCustomer)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.BankCustomerId);
        }
    }
}