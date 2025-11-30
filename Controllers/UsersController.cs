using Microsoft.AspNetCore.Mvc;
using OutdoorAdventure.Application.Abstractions;
using OutdoorAdventure.Application.DTOs;
using OutdoorAdventure.Domain.Entities;

namespace OutdoorAdventure.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _users;
        public UsersController(IUserRepository users) => _users = users;

        [HttpPost]
        public async Task<ActionResult<RegisterUserResponse>> Register(RegisterUserRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email))
                return BadRequest("Name and Email are required.");

            var user = new User(req.Name.Trim(), req.Email.Trim().ToLowerInvariant());
            await _users.AddAsync(user, ct);
            return Ok(new RegisterUserResponse(user.Id));
        }
    }
}
