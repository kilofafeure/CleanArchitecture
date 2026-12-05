using ApplicationLayer.Interfaces.Mappers;
using EnterpriseLayer;
using InterfaceAdapters_Models;

namespace InterfaceAdapters_Mappers
{
    public class BeerMapper : IMapper<CreateBeerRequest, BeerResponse, Beer>
    {
        public Beer ToEntity(CreateBeerRequest request)
        {
            return new Beer
            {
                Name = request.Name,
                Style = request.Style,
                Alcohol = request.Alcohol
            };
        }

        public BeerResponse ToDTO(Beer entity)
        {
            return new BeerResponse(entity.Id, entity.Name, entity.Style, entity.Alcohol);
        }
    }
}
