using System.ComponentModel.DataAnnotations;

namespace ApiContracts;

public class UserDto
{
    public int Id { get; set; }
    public required string UserName { get; set; }
}

public class CreateUserDto
{
    [Required, MinLength(1)] public required string UserName { get; set; }
    [Required, MinLength(1)] public required string Password { get; set; }
}

public class UpdateUserDto
{
    [Required, MinLength(1)] public required string UserName { get; set; }
    [Required, MinLength(1)] public required string Password { get; set; }
}
