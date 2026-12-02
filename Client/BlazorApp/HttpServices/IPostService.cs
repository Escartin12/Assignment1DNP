using ApiContracts;

namespace BlazorApp.HttpServices;

public interface IPostService
{
    Task<IReadOnlyList<PostDto>> GetManyAsync();
    Task<PostDto> GetSingleAsync(int id);
    Task<PostDto> CreateAsync(CreatePostDto request);
}
