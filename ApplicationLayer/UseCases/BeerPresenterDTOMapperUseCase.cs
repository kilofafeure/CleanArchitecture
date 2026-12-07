using ApplicationLayer.Exception;
using ApplicationLayer.Interfaces.Mappers;
using ApplicationLayer.Interfaces.Presenters;
using ApplicationLayer.Interfaces.Repositories;
using EnterpriseLayer;

namespace ApplicationLayer.UseCases;

public class BeerPresenterDTOMapperUseCase<TRequest, TResponse, TOutput>(
    IBeerRepository repository,
    IMapper<TRequest, TResponse, Beer> mapper,
    IPresenter<Beer, TOutput> presenter)
{
    public async Task<IEnumerable<TOutput>> GetBeersAsync()
    {
        var beers = await repository.GetAllAsync();
        return presenter.Present(beers);
    }

    public async Task<TResponse> AddBeerAsync(TRequest request)
    {
        var beer = mapper.ToEntity(request);

        if (string.IsNullOrWhiteSpace(beer.Name))
            throw new ValidationException("Beer name cannot be null or empty.");

        beer.Name = beer.Name.Trim();
        beer.Style = beer.Style.Trim();

        if (string.IsNullOrWhiteSpace(beer.Name))
            throw new ValidationException("Beer name cannot be null or empty.");

        if (beer.Alcohol < 0 || beer.Alcohol > 100)
            throw new ValidationException("Alcohol percentage must be between 0 and 100.");

        if (await repository.ExistsByNameAndStyleAsync(beer.Name, beer.Style))
            throw new ValidationException("A beer with that name and style already exists.");

        await repository.AddAsync(beer);

        return mapper.ToDTO(beer);
    }
}