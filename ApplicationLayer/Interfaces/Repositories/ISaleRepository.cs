using EnterpriseLayer;

namespace ApplicationLayer.Interfaces.Repositories;

public interface ISaleRepository : IRepository<Sale>, IRepositorySearch<Sale, Sale>
{
    Task<Sale> AddSaleAsync(Sale sale);
    Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
