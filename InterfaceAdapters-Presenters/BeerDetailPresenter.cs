using ApplicationLayer.Interfaces.Presenters;
using EnterpriseLayer;
using InterfaceAdapters_Presenters.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceAdapters_Presenters
{
    public class BeerDetailPresenter : IPresenter<Beer, BeerDetailViewModel>
    {
        public BeerDetailViewModel Present(Beer beer) => new ()
        {
            Id = beer.Id,
            Name = beer.Name,
            Alcohol = $"{beer.Alcohol}%",
            Style = beer.Style,
            Color = beer.IsStrongBeer() ? "red" : "green",
            Message = beer.IsStrongBeer() ? "This is a strong beer!" : string.Empty,
        };

        public IEnumerable<BeerDetailViewModel> Present(IEnumerable<Beer> beers)
        {
            return beers.Select(Present);
        }
    }
}
