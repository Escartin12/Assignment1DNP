using System.Net.Http.Json;
using System.Security.Claims;
using ApiContracts;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorApp.Auth;

public class SimpleAuthProvider(HttpClient httpClient) : AuthenticationStateProvider
{
    private ClaimsPrincipal currentClaimsPrincipal = new(new ClaimsIdentity());

    public async Task LoginAsync(string userName, string password)
    {
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("auth/login", new LoginRequest
        {
            UserName = userName,
            Password = password
        });

        if (!response.IsSuccessStatusCode)
        {
            string message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message)
                ? "Invalid user name or password."
                : message);
        }

        UserDto user = await response.Content.ReadFromJsonAsync<UserDto>()
            ?? throw new InvalidOperationException("The server returned an invalid user.");

        List<Claim> claims =
        [
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.NameIdentifier, user.Id.ToString())
        ];

        currentClaimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims, "forum"));
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(currentClaimsPrincipal)));
    }

    public void Logout()
    {
        currentClaimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(currentClaimsPrincipal)));
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
        Task.FromResult(new AuthenticationState(currentClaimsPrincipal));
}
