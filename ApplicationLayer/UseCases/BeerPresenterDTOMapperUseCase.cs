using ApplicationLayer.Exception;
using ApplicationLayer.Interfaces.Mappers;
using ApplicationLayer.Interfaces.Presenters;
using ApplicationLayer.Interfaces.Repositories;
using EnterpriseLayer;

namespace ApplicationLayer.UseCases;

public class BeerPresenterDTOMapperUseCase<TRequest, TResponse, TOutput>(
    IBeerRepository beerRepository,
    IRepository<Beer> repository,
    IMapper<TRequest, TResponse, Beer> mapper,
    IPresenter<Beer, TOutput> presenter)
{
    private readonly IRepository<Beer> _repository = repository;
    private readonly IBeerRepository _beerRepository = beerRepository;
    private readonly IPresenter<Beer, TOutput> _presenter = presenter;
    private readonly IMapper<TRequest, TResponse, Beer> _mapper = mapper;

    public async Task<IEnumerable<TOutput>> GetBeersAsync()
    {
        var beers = await _repository.GetAllAsync();
        return _presenter.Present(beers);
    }

    public async Task<TResponse> AddBeerAsync(TRequest request)
    {
        var beer = _mapper.ToEntity(request);

        if (string.IsNullOrWhiteSpace(beer.Name))
            throw new ValidationException("Beer name cannot be null or empty.");

        beer.Name = beer.Name.Trim();
        beer.Style = beer.Style.Trim();

        if (string.IsNullOrWhiteSpace(beer.Name))
            throw new ValidationException("Beer name cannot be null or empty.");

        if (beer.Alcohol < 0 || beer.Alcohol > 100)
            throw new ValidationException("Alcohol percentage must be between 0 and 100.");

        if (await _beerRepository.ExistsByNameAndStyleAsync(beer.Name, beer.Style))
            throw new ValidationException("A beer with that name and style already exists.");

        await _repository.AddAsync(beer);

        return _mapper.ToDTO(beer);
    }
}