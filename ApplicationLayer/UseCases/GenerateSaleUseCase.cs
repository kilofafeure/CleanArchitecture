using ApplicationLayer.Exception;
using ApplicationLayer.Interfaces.Mappers;
using ApplicationLayer.Interfaces.Repositories;
using EnterpriseLayer;

namespace ApplicationLayer.UseCases
{
    public class GenerateSaleUseCase<TRequest, TResponse>(
        ISaleRepository repository,
        IMapper<TRequest, TResponse, Sale> mapper)
    {
        private readonly ISaleRepository _repository = repository;
        private readonly IMapper<TRequest, TResponse, Sale> _mapper = mapper;

        public async Task<TResponse> ExecuteAsync(TRequest request)
        {
            var sale = _mapper.ToEntity(request);

            if (sale.Concepts.Count == 0)
            {
                throw new ValidationException("Sale must have at least one concept.");
            }

            if (sale.Concepts.Any(concept =>
                concept.IdBeer <= 0 || concept.Quantity <= 0 || concept.UnitPrice <= 0))
            {
                throw new ValidationException(
                    "Each sale concept must have a valid beer ID, positive quantity, and positive unit price.");
            }

            var savedSale = await _repository.AddSaleAsync(sale);
            return _mapper.ToDTO(savedSale);
        }
    }
}
