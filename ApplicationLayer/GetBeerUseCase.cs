using ApplicationLayer.Interfaces;
using EnterpriseLayer;

namespace ApplicationLayer
{
    public class GetBeerUseCase(IRepository beerRepository) : IRepository
    {
        private readonly IRepository _beerRepository = beerRepository;

        public async Task AddAsync(Beer beer)
        {
            await _beerRepository.AddAsync(beer);
        }

        public async Task<IEnumerable<Beer>> GetAllAsync()
        {
            return await _beerRepository.GetAllAsync();
        }

        public async Task<Beer> GetByIdAsync(int id)
        {
            return await _beerRepository.GetByIdAsync(id);
        }
    }
}
