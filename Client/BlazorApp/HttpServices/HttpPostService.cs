using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.HttpServices;

public class HttpPostService(HttpClient client) : IPostService
{
    public async Task<IReadOnlyList<PostDto>> GetManyAsync() =>
        await client.GetFromJsonAsync<List<PostDto>>("posts") ?? [];

    public async Task<PostDto> GetSingleAsync(int id) =>
        await client.GetFromJsonAsync<PostDto>($"posts/{id}")
        ?? throw new InvalidOperationException("Post not found.");

    public async Task<PostDto> CreateAsync(CreatePostDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("posts", request);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<PostDto>()
            ?? throw new InvalidOperationException("The server returned an invalid post.");
    }
}
