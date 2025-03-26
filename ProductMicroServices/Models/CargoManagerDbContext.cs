using Microsoft.EntityFrameworkCore;

namespace ProductMicroServices.Models
{
    public class CargoManagerDbContext: DbContext
    {
        public CargoManagerDbContext(DbContextOptions<CargoManagerDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Product Relationships
            modelBuilder.Entity<CargoDetails>()
                .HasOne(cd => cd.Product)
                .WithMany()
                .HasForeignKey(cd => cd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

    
}
