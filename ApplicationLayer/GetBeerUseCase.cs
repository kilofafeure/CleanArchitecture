using ApplicationLayer.Interfaces;
using EnterpriseLayer;

namespace ApplicationLayer
{
    public class GetBeerUseCase<T>(IRepository<T> beerRepository)
    {
        private readonly IRepository<T> _beerRepository = beerRepository;

        public async Task AddAsync(T entity)
        {
            await _beerRepository.AddAsync(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _beerRepository.GetAllAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _beerRepository.GetByIdAsync(id);
        }
    }
}
