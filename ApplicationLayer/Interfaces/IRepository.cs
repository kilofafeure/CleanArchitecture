using EnterpriseLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IRepository
    {
        Task<Beer> GetByIdAsync(int id);
        Task<IEnumerable<Beer>> GetAllAsync();
        Task AddAsync(Beer beer);
    }
}
