using System.ComponentModel.DataAnnotations;

namespace ApiContracts;

public class LoginRequest
{
    [Required, MinLength(1)]
    public required string UserName { get; set; }

    [Required, MinLength(1)]
    public required string Password { get; set; }
}
