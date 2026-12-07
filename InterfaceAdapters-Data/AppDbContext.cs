using EnterpriseLayer;
using InterfaceAdapters_Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InterfaceAdapters_Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Beer> Beers => Set<Beer>();
        public DbSet<SaleRecord> Sales => Set<SaleRecord>();
        public DbSet<SaleConceptRecord> Concepts => Set<SaleConceptRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Beer>().ToTable("Beer");
            modelBuilder.Entity<SaleRecord>().ToTable("Sale");
            modelBuilder.Entity<SaleConceptRecord>().ToTable("Concept");

            modelBuilder.Entity<SaleRecord>()
                .HasMany(sale => sale.Concepts)
                .WithOne()
                .HasForeignKey(concept => concept.IdSale)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
