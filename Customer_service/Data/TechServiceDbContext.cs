using Customer_service.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Customer_service.Data
{
    public class TechServiceDbContext : DbContext
    {
        public TechServiceDbContext()
        {

        }
        public TechServiceDbContext(DbContextOptions<TechServiceDbContext> options)
        {

        }
        public DbSet <Models.Customer> Customers { get; set; }
        public DbSet <Models.Device> Devices { get; set; }
        public DbSet <Models.RepairTask> RepairTasks { get; set; }
        public DbSet <Models.RepairOrder> RepairOrders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if(optionsBuilder.IsConfigured == false)
            {
                optionsBuilder.UseSqlServer("Server=localhost,1433;Database=TechServiceDb;User Id=sa;Password=Strong!Password123;Encrypt=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Devices)
                .WithOne(d => d.Customer)
                .HasForeignKey(c => c.CustomerId);

            modelBuilder.Entity<Device>()
                .HasMany(d => d.RepairOrders)
                .WithOne(c => c.Device)
                .HasForeignKey(d => d.DeviceId);

            modelBuilder.Entity<RepairOrder>()
                .HasMany(r => r.RepairTask)
                .WithOne(d => d.RepairOrder)
                .HasForeignKey(r => r.RepairOrderId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
