using ApiContracts;

namespace BlazorApp.HttpServices;

public interface IUserService
{
    Task<UserDto> CreateAsync(CreateUserDto request);
    Task<IReadOnlyList<UserDto>> GetManyAsync(string? userName = null);
}
