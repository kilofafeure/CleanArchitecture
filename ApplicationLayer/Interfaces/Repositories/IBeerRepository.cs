using EnterpriseLayer;

namespace ApplicationLayer.Interfaces.Repositories;

public interface IBeerRepository : IRepository<Beer>
{
    Task<bool> ExistsByNameAndStyleAsync(string name, string style);
}