using EnterpriseLayer;
using Microsoft.EntityFrameworkCore;

namespace InterfaceAdapters_Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Beer> Beers => Set<Beer>();
        public DbSet<Sale> Sales => Set<Sale>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Beer>().ToTable("Beer");

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.ToTable("Sale");
                entity.HasKey(sale => sale.Id);
                entity.Property(sale => sale.Id).ValueGeneratedOnAdd();
                entity.Property(sale => sale.Date).HasColumnName("CreationDate");

                entity.HasMany(sale => sale.Concepts)
                    .WithOne()
                    .HasForeignKey("IdSale")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Concept>(entity =>
            {
                entity.ToTable("Concept");
                entity.Property<int>("Id").ValueGeneratedOnAdd();
                entity.HasKey("Id");
                entity.Ignore(concept => concept.Price);
            });
        }
    }
}
