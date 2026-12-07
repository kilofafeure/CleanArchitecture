using EnterpriseLayer;

namespace ApplicationLayer.Interfaces.Repositories;

public interface ISaleRepository : IRepository<Sale>
{
    Task<Sale> AddSaleAsync(Sale sale);
    Task<IEnumerable<Sale>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
