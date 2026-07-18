using ERP360.Application.Interfaces.Repositories;
using ERP360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace ERP360.Infrastructure.Persistence
{

    public class ERPDbContext :
        DbContext,
        IUnitOfWork
    {
        public ERPDbContext(
            DbContextOptions<ERPDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<Product> Products => Set<Product>();

        public DbSet<Inventory> Inventories => Set<Inventory>();

        public DbSet<Order> Orders => Set<Order>();

        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public DbSet<Invoice> Invoices => Set<Invoice>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.CustomerCode)
                    .HasMaxLength(50);

                entity.Property(x => x.Email)
                    .HasMaxLength(250);

                entity.HasIndex(x => x.Email)
                    .IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.ProductCode)
                    .HasMaxLength(50);

                entity.Property(x => x.Name)
                    .HasMaxLength(200);

                entity.Property(x => x.Price)
                    .HasColumnType("decimal(18,2)");

                entity.HasIndex(x => x.ProductCode)
                    .IsUnique();
            });

            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId);

                entity.HasIndex(x => x.ProductId)
                    .IsUnique();
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.TotalAmount)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.UnitPrice)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(x => x.Order)
                    .WithMany(x => x.OrderItems)
                    .HasForeignKey(x => x.OrderId);

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId);
            });

            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Amount)
                    .HasColumnType("decimal(18,2)");

                entity.HasIndex(x => x.InvoiceNumber)
                    .IsUnique();
            });
        }
    }

}
