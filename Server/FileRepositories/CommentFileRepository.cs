using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class CommentFileRepository : JsonFileRepository<Comment>, ICommentRepository
{
    public CommentFileRepository() : base("comments.json") { }

    public async Task<Comment> AddAsync(Comment comment)
    {
        List<Comment> comments = await LoadAsync();
        comment.Id = comments.Count == 0 ? 1 : comments.Max(c => c.Id) + 1;
        comments.Add(comment);
        await SaveAsync(comments);
        return comment;
    }

    public async Task UpdateAsync(Comment comment)
    {
        List<Comment> comments = await LoadAsync();
        int index = comments.FindIndex(c => c.Id == comment.Id);
        if (index < 0) throw new InvalidOperationException($"Comment with ID '{comment.Id}' not found.");
        comments[index] = comment;
        await SaveAsync(comments);
    }

    public async Task DeleteAsync(int id)
    {
        List<Comment> comments = await LoadAsync();
        Comment? comment = comments.SingleOrDefault(c => c.Id == id);
        if (comment is null) throw new InvalidOperationException($"Comment with ID '{id}' not found.");
        comments.Remove(comment);
        await SaveAsync(comments);
    }

    public async Task<Comment> GetSingleAsync(int id)
    {
        Comment? comment = (await LoadAsync()).SingleOrDefault(c => c.Id == id);
        return comment ?? throw new InvalidOperationException($"Comment with ID '{id}' not found.");
    }

    public IQueryable<Comment> GetMany() => Load().AsQueryable();
}
