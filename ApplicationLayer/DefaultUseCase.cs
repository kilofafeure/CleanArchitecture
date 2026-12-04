using ApplicationLayer.Interfaces;

namespace ApplicationLayer
{
    public class DefaultUseCase<T>(IRepository<T> repository) where T : class
    {
        private readonly IRepository<T> _repository = repository;

        public async Task AddAsync(T entity)
        {
            await _repository.AddAsync(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
