using ApplicationLayer.Interfaces.Presenters;
using EnterpriseLayer;
using InterfaceAdapters_Presenters.ViewModels;

namespace InterfaceAdapters_Presenters
{
    public class BeerPresenter : IPresenter<Beer, BeerViewModel>
    {
        public BeerViewModel Present(Beer beer) => new()
        {
            Id = beer.Id,
            Name = beer.Name,
            Alcohol = $"{beer.Alcohol}%"
        };

        public IEnumerable<BeerViewModel> Present(IEnumerable<Beer> beers) =>
            beers.Select(Present);
    }
}
