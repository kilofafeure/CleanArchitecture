using ApplicationLayer.Interfaces.Mappers;
using EnterpriseLayer;
using InterfaceAdapters_Models;

namespace InterfaceAdapters_Mappers
{
    public class SaleMapper : IMapper<SaleRequest, SaleResponse, Sale>
    {
        public Sale ToEntity(SaleRequest request)
        {
            var concepts = request.Concepts
                .Select(concept => new Concept(
                    concept.IdBeer,
                    concept.Quantity,
                    concept.UnitPrice))
                .ToList();

            return new Sale(DateTime.UtcNow, concepts);
        }

        public SaleResponse ToDTO(Sale entity) =>
            new(
                entity.Id,
                entity.Date,
                entity.Total,
                entity.Concepts
                    .Select(concept => new SaleConceptResponse(
                        concept.IdBeer,
                        concept.Quantity,
                        concept.UnitPrice))
                    .ToList());
    }
}
