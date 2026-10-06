using Entities;
using RepositoryContracts;

namespace FileRepositories;

public class PostFileRepository : JsonFileRepository<Post>, IPostRepository
{
    public PostFileRepository() : base("posts.json") { }

    public async Task<Post> AddAsync(Post post)
    {
        List<Post> posts = await LoadAsync();
        post.Id = posts.Count == 0 ? 1 : posts.Max(p => p.Id) + 1;
        posts.Add(post);
        await SaveAsync(posts);
        return post;
    }

    public async Task UpdateAsync(Post post)
    {
        List<Post> posts = await LoadAsync();
        int index = posts.FindIndex(p => p.Id == post.Id);
        if (index < 0) throw new InvalidOperationException($"Post with ID '{post.Id}' not found.");
        posts[index] = post;
        await SaveAsync(posts);
    }

    public async Task DeleteAsync(int id)
    {
        List<Post> posts = await LoadAsync();
        Post? post = posts.SingleOrDefault(p => p.Id == id);
        if (post is null) throw new InvalidOperationException($"Post with ID '{id}' not found.");
        posts.Remove(post);
        await SaveAsync(posts);
    }

    public async Task<Post> GetSingleAsync(int id)
    {
        Post? post = (await LoadAsync()).SingleOrDefault(p => p.Id == id);
        return post ?? throw new InvalidOperationException($"Post with ID '{id}' not found.");
    }

    public IQueryable<Post> GetMany() => Load().AsQueryable();
}
