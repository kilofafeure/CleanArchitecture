using ApplicationLayer.Interfaces.Services;
using EnterpriseLayer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.UseCases
{
    public class GetPostUseCase(IExternalServiceAdapter<Post> adapter)
    {
        private readonly IExternalServiceAdapter<Post> _adapter = adapter;

        public async Task<IEnumerable<Post>> ExecuteAsync()
        {
            return await _adapter.GetDataAsync();
        }
    }
}
