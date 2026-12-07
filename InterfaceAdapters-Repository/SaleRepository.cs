using ApplicationLayer.Interfaces.Repositories;
using EnterpriseLayer;
using InterfaceAdapters_Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InterfaceAdapters_Repository
{
    public class SaleRepository(AppDbContext dbContext) : ISaleRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task AddAsync(Sale entity)
        {
            await _dbContext.Sales.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Sale> AddSaleAsync(Sale sale)
        {
            await _dbContext.Sales.AddAsync(sale);
            await _dbContext.SaveChangesAsync();
            return sale;
        }

        public async Task<IEnumerable<Sale>> GetAllAsync()
        {
            return await _dbContext.Sales
                .Include(sale => sale.Concepts)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _dbContext.Sales
                .Include(sale => sale.Concepts)
                .AsNoTracking()
                .FirstOrDefaultAsync(sale => sale.Id == id);
        }

        public async Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbContext.Sales
                .Include(sale => sale.Concepts)
                .AsNoTracking()
                .Where(sale => sale.Date >= startDate && sale.Date <= endDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Sale>> GetAsync(Expression<Func<Sale, bool>> predicate)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            return await _dbContext.Sales
                .AsNoTracking()
                .Where(predicate)
                .Include(sale => sale.Concepts)
                .ToListAsync();
        }
    }
}
