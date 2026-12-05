namespace ApplicationLayer.Interfaces
{
    public interface IMapper<TRequest, TResponse, TEntity>
    {
        TEntity ToEntity(TRequest request);
        TResponse ToDTO(TEntity entity);
    }
}
