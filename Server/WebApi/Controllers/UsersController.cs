using ApiContracts;
using Entities;
using Microsoft.AspNetCore.Mvc;
using RepositoryContracts;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserRepository userRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<UserDto>> GetMany([FromQuery] string? userName)
    {
        IQueryable<User> users = userRepository.GetMany();
        if (!string.IsNullOrWhiteSpace(userName))
        {
            users = users.Where(user => user.UserName.Contains(userName, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(users.AsEnumerable().Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetSingle(int id)
    {
        try { return Ok(ToDto(await userRepository.GetSingleAsync(id))); }
        catch (InvalidOperationException) { return NotFound(); }
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto request)
    {
        if (userRepository.GetMany().Any(user => user.UserName.Equals(request.UserName, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(new { message = "That user name is already in use." });
        }

        User created = await userRepository.AddAsync(new User { UserName = request.UserName, Password = request.Password });
        return CreatedAtAction(nameof(GetSingle), new { id = created.Id }, ToDto(created));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto request)
    {
        User? user = userRepository.GetMany().SingleOrDefault(existing => existing.Id == id);
        if (user is null) return NotFound();
        if (userRepository.GetMany().Any(existing => existing.Id != id && existing.UserName.Equals(request.UserName, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict(new { message = "That user name is already in use." });
        }

        user.UserName = request.UserName;
        user.Password = request.Password;
        await userRepository.UpdateAsync(user);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!userRepository.GetMany().Any(user => user.Id == id)) return NotFound();
        await userRepository.DeleteAsync(id);
        return NoContent();
    }

    private static UserDto ToDto(User user) => new() { Id = user.Id, UserName = user.UserName };
}
