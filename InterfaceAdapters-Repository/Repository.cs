using ApplicationLayer.Interfaces;
using EnterpriseLayer;
using InterfaceAdapters_Data;
using Microsoft.EntityFrameworkCore;

namespace InterfaceAdapters_Repository
{
    public class Repository(AppDbContext dbContext) : IRepository<Beer>
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task AddAsync(Beer beer)
        {
            await _dbContext.Beers.AddAsync(beer);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Beer>> GetAllAsync()
        {
            return await _dbContext.Beers.AsNoTracking().ToListAsync();
        }

        public async Task<Beer?> GetByIdAsync(int id)
        {
            return await _dbContext.Beers.FindAsync(id);
        }
    }
}
