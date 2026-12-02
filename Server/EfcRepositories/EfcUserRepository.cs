using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RepositoryContracts;

namespace EfcRepositories;

public class EfcUserRepository : IUserRepository
{
    private readonly ForumDbContext context;

    public EfcUserRepository(ForumDbContext context)
    {
        this.context = context;
    }

    public async Task<User> AddAsync(User user)
    {
        EntityEntry<User> entry = await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(User user)
    {
        if (!await context.Users.AnyAsync(existing => existing.Id == user.Id))
        {
            throw new InvalidOperationException($"User with ID '{user.Id}' not found.");
        }

        context.Users.Update(user);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        User? user = await context.Users.SingleOrDefaultAsync(existing => existing.Id == id);
        if (user is null)
        {
            throw new InvalidOperationException($"User with ID '{id}' not found.");
        }

        context.Users.Remove(user);
        await context.SaveChangesAsync();
    }

    public async Task<User> GetSingleAsync(int id)
    {
        User? user = await context.Users.SingleOrDefaultAsync(existing => existing.Id == id);
        if (user is null)
        {
            throw new InvalidOperationException($"User with ID '{id}' not found.");
        }

        return user;
    }

    public IQueryable<User> GetMany() => context.Users.AsQueryable();
}
