using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.HttpServices;

public class HttpCommentService(HttpClient client) : ICommentService
{
    public async Task<IReadOnlyList<CommentDto>> GetForPostAsync(int postId) =>
        await client.GetFromJsonAsync<List<CommentDto>>($"comments?postId={postId}") ?? [];

    public async Task<CommentDto> CreateAsync(CreateCommentDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("comments", request);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<CommentDto>()
            ?? throw new InvalidOperationException("The server returned an invalid comment.");
    }
}
