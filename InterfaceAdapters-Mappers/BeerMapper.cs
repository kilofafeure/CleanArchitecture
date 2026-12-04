using ApplicationLayer.Interfaces;
using EnterpriseLayer;
using InterfaceAdapters_Mappers.Dto;

namespace InterfaceAdapters_Mappers
{
    public class BeerMapper : IMapper<BeerRequestDTO, Beer>
    {
        public Beer ToEntity(BeerRequestDTO dto)
        {
            return new Beer
            {
                Id = dto.Id,
                Name = dto.Name,
                Style = dto.Style,
                Alcohol = dto.Alcohol
            };
        }

        public BeerRequestDTO ToDTO(Beer entity)
        {
            return new BeerRequestDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Style = entity.Style,
                Alcohol = entity.Alcohol
            };
        }
    }
}
