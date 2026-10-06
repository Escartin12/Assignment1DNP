using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using RepositoryContracts;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController(ICommentRepository commentRepository, IUserRepository userRepository, IPostRepository postRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<CommentDto>> GetMany([FromQuery] int? userId, [FromQuery] string? userName, [FromQuery] int? postId)
    {
        IQueryable<Comment> comments = commentRepository.GetMany();
        if (userId.HasValue) comments = comments.Where(comment => comment.UserId == userId.Value);
        if (postId.HasValue) comments = comments.Where(comment => comment.PostId == postId.Value);
        if (!string.IsNullOrWhiteSpace(userName))
        {
            HashSet<int> matchingUserIds = userRepository.GetMany()
                .Where(user => user.UserName.Contains(userName, StringComparison.OrdinalIgnoreCase))
                .Select(user => user.Id).ToHashSet();
            comments = comments.Where(comment => matchingUserIds.Contains(comment.UserId));
        }

        return Ok(comments.AsEnumerable().Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CommentDto>> GetSingle(int id)
    {
        try { return Ok(ToDto(await commentRepository.GetSingleAsync(id))); }
        catch (InvalidOperationException) { return NotFound(); }
    }

    [HttpPost]
    public async Task<ActionResult<CommentDto>> Create([FromBody] CreateCommentDto request)
    {
        if (!userRepository.GetMany().Any(user => user.Id == request.UserId)) return BadRequest(new { message = "The specified user does not exist." });
        if (!postRepository.GetMany().Any(post => post.Id == request.PostId)) return BadRequest(new { message = "The specified post does not exist." });
        Comment created = await commentRepository.AddAsync(new Comment { Body = request.Body, UserId = request.UserId, PostId = request.PostId });
        return CreatedAtAction(nameof(GetSingle), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCommentDto request)
    {
        Comment? comment = commentRepository.GetMany().SingleOrDefault(existing => existing.Id == id);
        if (comment is null) return NotFound();
        if (!userRepository.GetMany().Any(user => user.Id == request.UserId)) return BadRequest(new { message = "The specified user does not exist." });
        if (!postRepository.GetMany().Any(post => post.Id == request.PostId)) return BadRequest(new { message = "The specified post does not exist." });
        comment.Body = request.Body;
        comment.UserId = request.UserId;
        comment.PostId = request.PostId;
        await commentRepository.UpdateAsync(comment);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!commentRepository.GetMany().Any(comment => comment.Id == id)) return NotFound();
        await commentRepository.DeleteAsync(id);
        return NoContent();
    }

    private CommentDto ToDto(Comment comment)
    {
        User? author = userRepository.GetMany().SingleOrDefault(user => user.Id == comment.UserId);
        return new CommentDto { Id = comment.Id, Body = comment.Body, UserId = comment.UserId, PostId = comment.PostId, AuthorName = author?.UserName };
    }
}
