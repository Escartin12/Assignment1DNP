using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using RepositoryContracts;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController(IPostRepository postRepository, IUserRepository userRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<PostDto>> GetMany([FromQuery] string? title, [FromQuery] int? userId, [FromQuery] string? userName)
    {
        IQueryable<Post> posts = postRepository.GetMany();
        if (!string.IsNullOrWhiteSpace(title)) posts = posts.Where(post => post.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        if (userId.HasValue) posts = posts.Where(post => post.UserId == userId.Value);
        if (!string.IsNullOrWhiteSpace(userName))
        {
            HashSet<int> matchingUserIds = userRepository.GetMany()
                .Where(user => user.UserName.Contains(userName, StringComparison.OrdinalIgnoreCase))
                .Select(user => user.Id).ToHashSet();
            posts = posts.Where(post => matchingUserIds.Contains(post.UserId));
        }

        return Ok(posts.AsEnumerable().Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PostDto>> GetSingle(int id)
    {
        try { return Ok(ToDto(await postRepository.GetSingleAsync(id))); }
        catch (InvalidOperationException) { return NotFound(); }
    }

    [HttpPost]
    public async Task<ActionResult<PostDto>> Create([FromBody] CreatePostDto request)
    {
        if (!userRepository.GetMany().Any(user => user.Id == request.UserId)) return BadRequest(new { message = "The specified user does not exist." });
        Post created = await postRepository.AddAsync(new Post { Title = request.Title, Body = request.Body, UserId = request.UserId });
        return CreatedAtAction(nameof(GetSingle), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePostDto request)
    {
        Post? post = postRepository.GetMany().SingleOrDefault(existing => existing.Id == id);
        if (post is null) return NotFound();
        if (!userRepository.GetMany().Any(user => user.Id == request.UserId)) return BadRequest(new { message = "The specified user does not exist." });
        post.Title = request.Title;
        post.Body = request.Body;
        post.UserId = request.UserId;
        await postRepository.UpdateAsync(post);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!postRepository.GetMany().Any(post => post.Id == id)) return NotFound();
        await postRepository.DeleteAsync(id);
        return NoContent();
    }

    private PostDto ToDto(Post post)
    {
        User? author = userRepository.GetMany().SingleOrDefault(user => user.Id == post.UserId);
        return new PostDto { Id = post.Id, Title = post.Title, Body = post.Body, UserId = post.UserId, AuthorName = author?.UserName };
    }
}
