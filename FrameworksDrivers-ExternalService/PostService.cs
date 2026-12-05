using InterfaceAdapters_Adapters.Dtos;
using InterfaceAdapters_Adapters.Interfaces;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace FrameworksDrivers_ExternalService
{
    public class PostService : IExternalService<PostServiceDto>
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options;

        public PostService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
        }

        public async Task<IEnumerable<PostServiceDto>> GetContentAsync()
        {
            var response = await _httpClient.GetAsync(_httpClient.BaseAddress);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<PostServiceDto>>(content, _options) ?? [];  
        }
    }
}
