using Microsoft.EntityFrameworkCore;
using Profile.Models;

namespace Profile.Data;

public class ProfileDbContext : DbContext
{
    public ProfileDbContext(DbContextOptions<ProfileDbContext> options) : base(options) { }

    public DbSet<UserProfile> Users => Set<UserProfile>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<BlacklistedToken> BlacklistedTokens => Set<BlacklistedToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>().ToTable("Users");
        modelBuilder.Entity<Role>().ToTable("Roles");
        modelBuilder.Entity<Address>().ToTable("Addresses");

        modelBuilder.Entity<UserProfile>().HasKey(u => u.Id);
        modelBuilder.Entity<Role>().HasKey(r => r.Id);

        modelBuilder.Entity<UserProfile>()
            .Property(u => u.Username).HasMaxLength(100).IsRequired();

        modelBuilder.Entity<UserProfile>()
            .Property(u => u.Email).HasMaxLength(256).IsRequired();

        modelBuilder.Entity<UserProfile>()
            .Property(u => u.Password).HasMaxLength(256).IsRequired();

        modelBuilder.Entity<Role>()
            .Property(r => r.Name).HasMaxLength(50).IsRequired();

        modelBuilder.Entity<UserProfile>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<UserProfile>().HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<UserProfile>()
            .HasOne(u => u.Role)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserProfile>()
            .HasMany(u => u.Addresses)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "User" }
        );
    }
}