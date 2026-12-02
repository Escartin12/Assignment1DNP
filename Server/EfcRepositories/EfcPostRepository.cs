using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RepositoryContracts;

namespace EfcRepositories;

public class EfcPostRepository : IPostRepository
{
    private readonly ForumDbContext context;

    public EfcPostRepository(ForumDbContext context)
    {
        this.context = context;
    }

    public async Task<Post> AddAsync(Post post)
    {
        EntityEntry<Post> entry = await context.Posts.AddAsync(post);
        await context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(Post post)
    {
        if (!await context.Posts.AnyAsync(existing => existing.Id == post.Id))
        {
            throw new InvalidOperationException($"Post with ID '{post.Id}' not found.");
        }

        context.Posts.Update(post);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Post? post = await context.Posts.SingleOrDefaultAsync(existing => existing.Id == id);
        if (post is null)
        {
            throw new InvalidOperationException($"Post with ID '{id}' not found.");
        }

        context.Posts.Remove(post);
        await context.SaveChangesAsync();
    }

    public async Task<Post> GetSingleAsync(int id)
    {
        Post? post = await context.Posts.SingleOrDefaultAsync(existing => existing.Id == id);
        if (post is null)
        {
            throw new InvalidOperationException($"Post with ID '{id}' not found.");
        }

        return post;
    }

    public IQueryable<Post> GetMany() => context.Posts.AsQueryable();
}
