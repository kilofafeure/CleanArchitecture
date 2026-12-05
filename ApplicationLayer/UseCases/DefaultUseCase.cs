using ApplicationLayer.Interfaces.Presenters;
using ApplicationLayer.Interfaces.Repositories;

namespace ApplicationLayer.UseCases
{
    public class DefaultUseCase<TEntity, TOutput>(IRepository<TEntity> repository, IPresenter<TEntity, TOutput> presenter) where TEntity : class
    {
        private readonly IRepository<TEntity> _repository = repository;
        private readonly IPresenter<TEntity, TOutput> _presenter = presenter;

        public async Task AddAsync(TEntity entity)
        {
            await _repository.AddAsync(entity);
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<TOutput?> GetByIdWithPresenterAsync(int id)
        {
            var beer = await _repository.GetByIdAsync(id);
            return beer is null ? default : _presenter.Present(beer);
        }

        public async Task<IEnumerable<TOutput>> GetAllWithPresenterAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _presenter.Present(entities);
        }

        public async Task<IEnumerable<TEntity>> GetAllEntitiesAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
