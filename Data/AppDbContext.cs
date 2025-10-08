using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using LinqLaboratory.Models;

namespace LinqLaboratory.Data
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");

            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.ClientId).HasName("PRIMARY");
                entity.ToTable("clients");
                entity.Property(e => e.ClientId).HasColumnType("int(11)");
                entity.Property(e => e.ClientName).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.OrderId).HasName("PRIMARY");
                entity.ToTable("orders");
                entity.HasIndex(e => e.ClientId, "ClientId");
                entity.Property(e => e.OrderId).HasColumnType("int(11)");
                entity.Property(e => e.ClientId).HasColumnType("int(11)");
                entity.Property(e => e.OrderDate).HasColumnType("datetime");

                entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                    .HasForeignKey(d => d.ClientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("orders_ibfk_1");
            });

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.HasKey(e => e.OrderDetailId).HasName("PRIMARY");
                entity.ToTable("orderdetails");
                entity.HasIndex(e => e.OrderId, "OrderId");
                entity.HasIndex(e => e.ProductId, "ProductId");
                entity.Property(e => e.OrderDetailId).HasColumnType("int(11)");
                entity.Property(e => e.OrderId).HasColumnType("int(11)");
                entity.Property(e => e.ProductId).HasColumnType("int(11)");
                entity.Property(e => e.Quantity).HasColumnType("int(11)");

                entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.OrderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("orderdetails_ibfk_1");

                entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails)
                    .HasForeignKey(d => d.ProductId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("orderdetails_ibfk_2");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductId).HasName("PRIMARY");
                entity.ToTable("products");
                entity.Property(e => e.ProductId).HasColumnType("int(11)");
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Price).HasPrecision(10, 2);
                entity.Property(e => e.ProductName).HasMaxLength(100);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}