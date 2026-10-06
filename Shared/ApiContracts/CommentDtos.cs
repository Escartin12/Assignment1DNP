using System.ComponentModel.DataAnnotations;

namespace ApiContracts;

public class CommentDto
{
    public int Id { get; set; }
    public required string Body { get; set; }
    public int UserId { get; set; }
    public int PostId { get; set; }
    public string? AuthorName { get; set; }
}

public class CreateCommentDto
{
    [Required, MinLength(1)] public required string Body { get; set; }
    [Range(1, int.MaxValue)] public int UserId { get; set; }
    [Range(1, int.MaxValue)] public int PostId { get; set; }
}

public class UpdateCommentDto : CreateCommentDto { }
