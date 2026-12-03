using ApplicationLayer.Interfaces;
using EnterpriseLayer;
using InterfaceAdapters_Data;
using InterfaceAdapters_Models;
using Microsoft.EntityFrameworkCore;

namespace InterfaceAdapters_Repository
{
    public class Repository(AppDbContext dbContext) : IRepository<BeerModel>
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task AddAsync(BeerModel beer)
        {
            await _dbContext.Beers.AddAsync(beer);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<BeerModel>> GetAllAsync()
        {
            return await _dbContext.Beers.AsNoTracking().ToListAsync();
        }

        public async Task<BeerModel> GetByIdAsync(int id)
        {
            return await _dbContext.Beers.FindAsync(id)
                ?? throw new KeyNotFoundException($"No se encontró la cerveza con id {id}.");
        }
    }
}
