using Microsoft.EntiyFrameworkCore;
using MyApp.Entities;
using System;

namespace MyApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets (Tables)
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<TableEntity> Tables { get; set; }
        public DbSet<ConstellationEntity> Constellations { get; set; }
        public DbSet<MenuItemEntity> MenuItems { get; set; }
        public DbSet<OrderEntity> Orders { get; set; }
        public DbSet<OrderItemEntity> OrderItems { get; set; }
        public DbSet<LoginSessionEntity> LoginSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // ✅ call base first

            // ---------------- Relationships ----------------
            // USERS
            modelBuilder.Entity<UserEntity>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserEntity>()
                .HasMany(u => u.LoginSessions)
                .WithOne(ls => ls.User)
                .HasForeignKey(ls => ls.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // TABLES
            modelBuilder.Entity<TableEntity>()
                .HasOne(t => t.Constellation)
                .WithMany(c => c.Tables)
                .HasForeignKey(t => t.ConstellationId)
                .OnDelete(DeleteBehavior.SetNull);

            // CONSTELLATIONS
            modelBuilder.Entity<ConstellationEntity>()
                .HasMany(c => c.Tables)
                .WithOne(t => t.Constellation)
                .HasForeignKey(t => t.ConstellationId);

            // MENU ITEMS
            modelBuilder.Entity<MenuItemEntity>()
                .HasMany(mi => mi.OrderItems)
                .WithOne(oi => oi.MenuItem)
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // ORDERS
            modelBuilder.Entity<OrderEntity>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // ORDER ITEMS
            modelBuilder.Entity<OrderItemEntity>()
                .HasOne(oi => oi.MenuItem)
                .WithMany(mi => mi.OrderItems)
                .HasForeignKey(oi => oi.MenuItemId);

            // LOGIN SESSIONS
            modelBuilder.Entity<LoginSessionEntity>()
                .HasOne(ls => ls.User)
                .WithMany(u => u.LoginSessions)
                .HasForeignKey(ls => ls.UserId);

            // ---------------- Seed Data ----------------
            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@example.com",
                    Password = "admin123",
                    Role = "Admin",
                    CreatedAt = new DateTime(2025, 11, 18, 12, 0, 0)
                },
                new UserEntity
                {
                    Id = 2,
                    Username = "user",
                    Email = "user@example.com",
                    Password = "user123",
                    Role = "User",
                    CreatedAt = new DateTime(2025, 11, 18, 12, 0, 0)
                }
            );

            modelBuilder.Entity<TableEntity>().HasData(
                new TableEntity { Id = 1, Capacity = 4, Status = "Available", ConstellationId = 1 },
                new TableEntity { Id = 2, Capacity = 2, Status = "Occupied", ConstellationId = 2 }
            );
        }
    }
}
