using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceAdapters_Adapters.Interfaces
{
    public interface IExternalService<T>
    {
        public Task<IEnumerable<T>> GetContentAsync();
    }
}
