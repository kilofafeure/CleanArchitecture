using ApplicationLayer.Exception;
using ApplicationLayer.Interfaces;
using EnterpriseLayer;
using System;
namespace ApplicationLayer
{
    public class AddBeerUseCase<TRequest, TResponse>(IRepository<Beer> repository, IMapper<TRequest, TResponse, Beer> mapper)
    {
        private readonly IRepository<Beer> _repository = repository;
        private readonly IMapper<TRequest, TResponse, Beer> _mapper = mapper;

        public async Task<TResponse> ExecuteAsync(TRequest request)
        {
            var beer = _mapper.ToEntity(request);

            if (string.IsNullOrWhiteSpace(beer.Name))
            {
                throw new ValidationException("Beer name cannot be null or empty.");
            }

            if (beer.Alcohol < 0 || beer.Alcohol > 100)
            {
                throw new ValidationException("Alcohol percentage must be between 0 and 100.");
            }

            await _repository.AddAsync(beer);
            return _mapper.ToDTO(beer);
        }
    }
}
