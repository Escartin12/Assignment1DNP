using System.ComponentModel.DataAnnotations;

namespace ApiContracts;

public class PostDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
    public int UserId { get; set; }
    public string? AuthorName { get; set; }
}

public class CreatePostDto
{
    [Required, MinLength(1)] public required string Title { get; set; }
    [Required, MinLength(1)] public required string Body { get; set; }
    [Range(1, int.MaxValue)] public int UserId { get; set; }
}

public class UpdatePostDto : CreatePostDto { }
