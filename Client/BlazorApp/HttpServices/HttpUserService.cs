using System.Net.Http.Json;
using ApiContracts;

namespace BlazorApp.HttpServices;

public class HttpUserService(HttpClient client) : IUserService
{
    public async Task<UserDto> CreateAsync(CreateUserDto request)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("users", request);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<UserDto>()
            ?? throw new InvalidOperationException("The server returned an invalid user.");
    }

    public async Task<IReadOnlyList<UserDto>> GetManyAsync(string? userName = null)
    {
        string path = string.IsNullOrWhiteSpace(userName) ? "users" : $"users?userName={Uri.EscapeDataString(userName)}";
        return await client.GetFromJsonAsync<List<UserDto>>(path) ?? [];
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
    }
}
