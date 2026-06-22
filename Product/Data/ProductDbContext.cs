using Microsoft.EntityFrameworkCore;
using Product.Models;

namespace Product.Data;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

    public DbSet<ProductItem> Products => Set<ProductItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<Category>().HasKey(c => c.Id);
        modelBuilder.Entity<Category>().Property(c => c.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        var p = modelBuilder.Entity<ProductItem>();
        p.ToTable("Products");
        p.HasKey(x => x.Id);
        p.Property(x => x.Name).HasMaxLength(150).IsRequired();
        p.Property(x => x.Price).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        p.Property(x => x.Stock).HasDefaultValue(0);
        p.Property(x => x.IsActive).HasDefaultValue(true);

        p.HasOne(x => x.Category)
         .WithMany(c => c.Products)
         .HasForeignKey(x => x.CategoryId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}