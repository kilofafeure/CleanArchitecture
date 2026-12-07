using ApplicationLayer.Interfaces.Repositories;
using EnterpriseLayer;
using InterfaceAdapters_Data;
using InterfaceAdapters_Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InterfaceAdapters_Repository
{
    public class SaleRepository(AppDbContext dbContext) : ISaleRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task AddAsync(Sale entity)
        {
            await AddSaleAsync(entity);
        }

        public async Task<Sale> AddSaleAsync(Sale sale)
        {
            var saleRecord = new SaleRecord
            {
                CreationDate = sale.Date,
                Total = sale.Total,
                Concepts = sale.Concepts.Select(concept => new SaleConceptRecord
                {
                    IdBeer = concept.IdBeer,
                    Quantity = concept.Quantity,
                    UnitPrice = concept.UnitPrice
                }).ToList()
            };

            await _dbContext.Sales.AddAsync(saleRecord);
            await _dbContext.SaveChangesAsync();

            return ToEntity(saleRecord);
        }

        public async Task<IEnumerable<Sale>> GetAllAsync()
        {
            var saleRecords = await _dbContext.Sales
                .Include(sale => sale.Concepts)
                .AsNoTracking()
                .ToListAsync();

            return [.. saleRecords.Select(ToEntity)];
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            var saleRecord = await _dbContext.Sales
                .Include(sale => sale.Concepts)
                .AsNoTracking()
                .FirstOrDefaultAsync(sale => sale.Id == id);

            return saleRecord is null ? null : ToEntity(saleRecord);
        }

        public async Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var saleRecords = await _dbContext.Sales
                .Include(sale => sale.Concepts)
                .AsNoTracking()
                .Where(sale => sale.CreationDate >= startDate && sale.CreationDate <= endDate)
                .ToListAsync();

            return [.. saleRecords.Select(ToEntity)];
        }

        private static Sale ToEntity(SaleRecord record)
        {
            var concepts = record.Concepts
                .Select(concept => new Concept(
                    concept.IdBeer,
                    concept.Quantity,
                    concept.UnitPrice))
                .ToList();

            return new Sale(record.Id, record.CreationDate, concepts);
        }
    }
}