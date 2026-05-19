using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<WarehouseZone> WarehouseZones { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<WarehouseZone>()
                .HasIndex(z => z.Code)
                .IsUnique();
            modelBuilder.Entity<Warehouse>()
            .HasMany(w => w.Zones)
            .WithOne(z => z.Warehouse)
            .HasForeignKey(z => z.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<WarehouseZone>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Capacity);
                entity.Property(e => e.IsActive);
                entity.Property(e => e.CreatedAt);
                entity.Property(e => e.UpdatedAt);
            });
        }
    }
}
