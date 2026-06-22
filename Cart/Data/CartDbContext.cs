using Microsoft.EntityFrameworkCore;
using Cart.Models;

namespace Cart.Data;

public class CartDbContext : DbContext
{
    public CartDbContext(DbContextOptions<CartDbContext> options) : base(options) { }

    public DbSet<Cart.Models.Cart> Carts => Set<Cart.Models.Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var c = modelBuilder.Entity<Cart.Models.Cart>();
        c.ToTable("Carts");
        c.HasKey(x => x.Id);
        

        var i = modelBuilder.Entity<CartItem>();
        i.ToTable("CartItems");
        i.HasKey(x => x.Id);


        c.HasMany(x => x.Items)
         .WithOne(x => x.Cart!)
         .HasForeignKey(x => x.CartId)
         .OnDelete(DeleteBehavior.Cascade);

        i.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();
        i.Property(x => x.Quantity).IsRequired();
    }
}