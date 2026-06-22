using Microsoft.EntityFrameworkCore;
using Wallet.Models;

namespace Wallet.Data;

public class WalletDbContext : DbContext
{
    public WalletDbContext(DbContextOptions<WalletDbContext> options) : base(options) { }

    public DbSet<WalletAccount> Wallets => Set<WalletAccount>();
    public DbSet<WalletTransaction> Transactions => Set<WalletTransaction>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var w = model.Entity<WalletAccount>();
        w.ToTable("Wallets");
        w.HasKey(x => x.Id);
        w.HasIndex(x => x.UserId).IsUnique(); 
        w.Property(x => x.Balance).HasColumnType("decimal(18,2)").HasDefaultValue(0);

        var t = model.Entity<WalletTransaction>();
        t.ToTable("WalletTransactions");
        t.HasKey(x => x.Id);
        t.Property(x => x.Amount).HasColumnType("decimal(18,2)").IsRequired();
        t.Property(x => x.Type).HasMaxLength(20).IsRequired();
        

        w.HasMany(x => x.Transactions)
         .WithOne(x => x.Wallet!)
         .HasForeignKey(x => x.WalletAccountId)
         .OnDelete(DeleteBehavior.Cascade);
    }
}