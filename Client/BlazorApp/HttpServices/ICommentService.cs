using ApiContracts;

namespace BlazorApp.HttpServices;

public interface ICommentService
{
    Task<IReadOnlyList<CommentDto>> GetForPostAsync(int postId);
    Task<CommentDto> CreateAsync(CreateCommentDto request);
}
