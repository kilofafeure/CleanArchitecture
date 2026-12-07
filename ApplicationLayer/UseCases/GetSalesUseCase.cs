using ApplicationLayer.Interfaces.Mappers;
using ApplicationLayer.Interfaces.Repositories;
using EnterpriseLayer;
using System.Linq.Expressions;

namespace ApplicationLayer.UseCases;

public class GetSalesUseCase<TRequest, TResponse>(
    ISaleRepository repository,
    IMapper<TRequest, TResponse, Sale> mapper)
{
    private readonly ISaleRepository _repository = repository;
    private readonly IMapper<TRequest, TResponse, Sale> _mapper = mapper;

    public async Task<TResponse?> GetByIdAsync(int id)
    {
        var sale = await _repository.GetByIdAsync(id);
        return sale is null ? default : _mapper.ToDTO(sale);
    }

    public async Task<IReadOnlyList<TResponse>> GetAllAsync()
    {
        var sales = await _repository.GetAllAsync();
        return [.. sales.Select(_mapper.ToDTO)];
    }

    public async Task<IReadOnlyList<TResponse>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var sales = await _repository.GetByDateRangeAsync(startDate, endDate);
        return [.. sales.Select(_mapper.ToDTO)];
    }

    public async Task<IReadOnlyList<TResponse>> ExecuteAsync(Expression<Func<Sale, bool>> predicate)
    {
        var sales = await _repository.GetAsync(predicate);
        return [.. sales.Select(_mapper.ToDTO)];
    }
}
