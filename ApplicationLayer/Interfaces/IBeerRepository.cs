using EnterpriseLayer;

namespace ApplicationLayer.Interfaces;

public interface IBeerRepository : IRepository<Beer>
{
    Task<bool> ExistsByNameAndStyleAsync(string name, string style);
}