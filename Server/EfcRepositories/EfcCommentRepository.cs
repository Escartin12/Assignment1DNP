using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using RepositoryContracts;

namespace EfcRepositories;

public class EfcCommentRepository : ICommentRepository
{
    private readonly ForumDbContext context;

    public EfcCommentRepository(ForumDbContext context)
    {
        this.context = context;
    }

    public async Task<Comment> AddAsync(Comment comment)
    {
        EntityEntry<Comment> entry = await context.Comments.AddAsync(comment);
        await context.SaveChangesAsync();
        return entry.Entity;
    }

    public async Task UpdateAsync(Comment comment)
    {
        if (!await context.Comments.AnyAsync(existing => existing.Id == comment.Id))
        {
            throw new InvalidOperationException($"Comment with ID '{comment.Id}' not found.");
        }

        context.Comments.Update(comment);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Comment? comment = await context.Comments.SingleOrDefaultAsync(existing => existing.Id == id);
        if (comment is null)
        {
            throw new InvalidOperationException($"Comment with ID '{id}' not found.");
        }

        context.Comments.Remove(comment);
        await context.SaveChangesAsync();
    }

    public async Task<Comment> GetSingleAsync(int id)
    {
        Comment? comment = await context.Comments.SingleOrDefaultAsync(existing => existing.Id == id);
        if (comment is null)
        {
            throw new InvalidOperationException($"Comment with ID '{id}' not found.");
        }

        return comment;
    }

    public IQueryable<Comment> GetMany() => context.Comments.AsQueryable();
}
