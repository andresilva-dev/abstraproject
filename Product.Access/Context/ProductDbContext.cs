using Microsoft.EntityFrameworkCore;
using ProductEntity = Product.Domain.Product;
using UserEntity = Product.Domain.User;

namespace Product.Access.Context
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
        }

        public DbSet<ProductEntity> Products { get; set; }
        public DbSet<UserEntity> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductEntity>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(120);
                entity.Property(p => p.Price).HasColumnType("TEXT");
                entity.Property(p => p.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).HasConversion<string>().IsRequired().HasMaxLength(20);
                entity.Property(u => u.IsActive).HasDefaultValue(true);
            });
        }
    }
}

