using ApplicationLayer.Interfaces.Services;
using EnterpriseLayer;
using InterfaceAdapters_Adapters.Dtos;
using InterfaceAdapters_Adapters.Interfaces;

namespace InterfaceAdapters_Adapters.Services
{
    public class PostExternalServiceAdapter(IExternalService<PostServiceDto> externalService) : IExternalServiceAdapter<Post>
    {
        private readonly IExternalService<PostServiceDto> _externalService = externalService;

        public async Task<IEnumerable<Post>> GetDataAsync()
        {
            var postsEs = await _externalService.GetContentAsync();
            var posts = postsEs.Select(postEs => new Post
            {
                Id = postEs.Id,
                Title = postEs.Title,
                Body = postEs.Body
            });
            return posts;
        }
    }
}
