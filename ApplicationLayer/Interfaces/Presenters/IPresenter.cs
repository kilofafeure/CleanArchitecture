namespace ApplicationLayer.Interfaces.Presenters
{
    public interface IPresenter<TEntity, TOutput>
    {
        public IEnumerable<TOutput> Present(IEnumerable<TEntity> entities);
        public TOutput Present(TEntity entity);
    }
}
        