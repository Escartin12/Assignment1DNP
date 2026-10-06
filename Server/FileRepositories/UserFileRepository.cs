using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class UserFileRepository : JsonFileRepository<User>, IUserRepository
{
    public UserFileRepository() : base("users.json") { }

    public async Task<User> AddAsync(User user)
    {
        List<User> users = await LoadAsync();
        user.Id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;
        users.Add(user);
        await SaveAsync(users);
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        List<User> users = await LoadAsync();
        int index = users.FindIndex(u => u.Id == user.Id);
        if (index < 0) throw new InvalidOperationException($"User with ID '{user.Id}' not found.");
        users[index] = user;
        await SaveAsync(users);
    }

    public async Task DeleteAsync(int id)
    {
        List<User> users = await LoadAsync();
        User? user = users.SingleOrDefault(u => u.Id == id);
        if (user is null) throw new InvalidOperationException($"User with ID '{id}' not found.");
        users.Remove(user);
        await SaveAsync(users);
    }

    public async Task<User> GetSingleAsync(int id)
    {
        User? user = (await LoadAsync()).SingleOrDefault(u => u.Id == id);
        return user ?? throw new InvalidOperationException($"User with ID '{id}' not found.");
    }

    public IQueryable<User> GetMany() => Load().AsQueryable();
}
