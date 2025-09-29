using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace SalesService.Data
{
    public class SalesContext : DbContext
    {
        public SalesContext(DbContextOptions<SalesContext> options) : base(options)
        {
        }

        public virtual DbSet<Sale> Sales { get; set; }
        public virtual DbSet<SaleItem> SaleItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CustomerEmail).IsRequired().HasMaxLength(200);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SaleDate).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.Status).HasConversion<string>();
                
                // Relacionamento com SaleItems
                entity.HasMany(s => s.Items)
                      .WithOne()
                      .HasForeignKey("SaleId")
                      .OnDelete(DeleteBehavior.Cascade);

                // Índices para melhor performance
                entity.HasIndex(e => e.CustomerEmail);
                entity.HasIndex(e => e.SaleDate);
                entity.HasIndex(e => e.Status);
            });

            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
                
                // Índice para ProductId
                entity.HasIndex(e => e.ProductId);
            });

            // Seed data
            var saleId = 1;
            var sale = new Sale
            {
                Id = saleId,
                CustomerName = "João Silva",
                CustomerEmail = "joao.silva@email.com",
                SaleDate = DateTime.UtcNow,
                TotalAmount = 2899.98m,
                Status = SaleStatus.Completed
            };

            modelBuilder.Entity<Sale>().HasData(sale);

            modelBuilder.Entity<SaleItem>().HasData(
                new SaleItem
                {
                    Id = 1,
                    ProductId = 1,
                    ProductName = "Notebook Dell Inspiron",
                    Quantity = 1,
                    UnitPrice = 2499.99m,
                    TotalPrice = 2499.99m
                },
                new SaleItem
                {
                    Id = 2,
                    ProductId = 2,
                    ProductName = "Mouse Logitech MX Master 3",
                    Quantity = 1,
                    UnitPrice = 399.99m,
                    TotalPrice = 399.99m
                }
            );

            // Configurar a propriedade de navegação SaleId para SaleItem
            modelBuilder.Entity<SaleItem>()
                .Property<int>("SaleId");
            
            modelBuilder.Entity<SaleItem>()
                .HasData(new { Id = 1, ProductId = 1, ProductName = "Notebook Dell Inspiron", Quantity = 1, UnitPrice = 2499.99m, TotalPrice = 2499.99m, SaleId = saleId });
            
            modelBuilder.Entity<SaleItem>()
                .HasData(new { Id = 2, ProductId = 2, ProductName = "Mouse Logitech MX Master 3", Quantity = 1, UnitPrice = 399.99m, TotalPrice = 399.99m, SaleId = saleId });
        }
    }
}