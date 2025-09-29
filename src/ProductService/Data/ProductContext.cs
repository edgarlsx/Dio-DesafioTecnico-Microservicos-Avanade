using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace ProductService.Data
{
    public class ProductContext : DbContext
    {
        public ProductContext(DbContextOptions<ProductContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Category).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
                
                // Index para melhor performance
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.IsActive);
            });

            // Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Notebook Dell Inspiron",
                    Description = "Notebook Dell Inspiron 15 3000, Intel Core i5, 8GB RAM, 256GB SSD",
                    Price = 2499.99m,
                    Stock = 10,
                    Category = "Eletrônicos",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Mouse Logitech MX Master 3",
                    Description = "Mouse sem fio Logitech MX Master 3 para produtividade",
                    Price = 399.99m,
                    Stock = 25,
                    Category = "Acessórios",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                },
                new Product
                {
                    Id = 3,
                    Name = "Teclado Mecânico Corsair K95",
                    Description = "Teclado mecânico gamer Corsair K95 RGB Platinum XT",
                    Price = 899.99m,
                    Stock = 15,
                    Category = "Acessórios",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    IsActive = true
                }
            );
        }
    }
}