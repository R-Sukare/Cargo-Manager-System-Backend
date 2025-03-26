using Microsoft.EntityFrameworkCore;

namespace CargoManager.Models
{
    public class CargoManagerDbContext : DbContext
    {
        public CargoManagerDbContext(DbContextOptions<CargoManagerDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Administrator> Administrators { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CargoDetails> CargoDetails { get; set; }
        public DbSet<CargoOrder> CargoOrders { get; set; }
        public DbSet<CargoType> CargoTypes { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<GatePass> GatePasses { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // City Relationships
            modelBuilder.Entity<CargoOrder>()
                .HasOne(co => co.DestinationCity)
                .WithMany()
                .HasForeignKey(co => co.DestinationCityId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee Relationships
            modelBuilder.Entity<CargoOrder>()
                .HasOne(co => co.Employee)
                .WithMany()
                .HasForeignKey(co => co.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer Relationships
            modelBuilder.Entity<CargoOrder>()
                .HasOne(co => co.Customer)
                .WithMany()
                .HasForeignKey(co => co.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cargo Type Relationships
            modelBuilder.Entity<CargoOrder>()
                .HasOne(co => co.CargoType)
                .WithMany()
                .HasForeignKey(co => co.CargoTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cargo Order to Cargo Details (One-to-Many)
            modelBuilder.Entity<CargoDetails>()
                .HasOne(cd => cd.CargoOrder)
                .WithMany(co => co.CargoDetails)
                .HasForeignKey(cd => cd.CargoOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product Relationships
            modelBuilder.Entity<CargoDetails>()
                .HasOne(cd => cd.Product)
                .WithMany()
                .HasForeignKey(cd => cd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // GatePass Relationships
            modelBuilder.Entity<CargoOrder>()
                .HasOne(co => co.StartGatePass)
                .WithMany()
                .HasForeignKey(co => co.StartGatePassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CargoOrder>()
                .HasOne(co => co.DestinationGatePass)
                .WithMany()
                .HasForeignKey(co => co.DestinationGatePassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Administrator)
                .WithMany(a => a.Employees)
                .HasForeignKey(e => e.AdministratorId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}