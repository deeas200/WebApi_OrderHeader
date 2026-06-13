using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using WebApi_OrderHeader.Models.DomainModels.OrderAggregates;

namespace WebApi_OrderHeader.Models.DBContext
{
    public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // تنظیمات جدول Order
                modelBuilder.Entity<Order>(entity =>
                {
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.GuidKey).HasDefaultValueSql("NEWID()");
                    entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(200);
                    entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
                });

                // تنظیمات جدول OrderItem
                modelBuilder.Entity<OrderItem>(entity =>
                {
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
                    entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
                    entity.Property(e => e.TotalPrice).HasPrecision(18, 2);

                    // رابطه: هر OrderItem به یک Order تعلق دارد
                    entity.HasOne(e => e.Order)
                          .WithMany(e => e.OrderItems)
                          .HasForeignKey(e => e.OrderId)
                          .OnDelete(DeleteBehavior.Cascade);
                });
            }
        
    }
}
