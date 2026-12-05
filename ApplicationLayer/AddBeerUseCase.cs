using ApplicationLayer.Exception;
using ApplicationLayer.Interfaces;
using EnterpriseLayer;
using System;
namespace ApplicationLayer
{
    public class AddBeerUseCase<TDTO>(IRepository<Beer> repository, IMapper<TDTO, Beer> mapper)
    {
        private readonly IRepository<Beer> _repository = repository;
        private readonly IMapper<TDTO, Beer> _mapper = mapper;

        public async Task<TDTO> ExecuteAsync(TDTO dto)
        {
            var beer = _mapper.ToEntity(dto);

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
