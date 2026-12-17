using Application.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Inputs.UserManagement;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("~/api/me")]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        if (!TryGetLocalUserId(out var userId))
            return BadRequest("User not properly provisioned");

        var profile = await _userService.GetProfileAsync(userId, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut("~/api/me")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetLocalUserId(out var userId))
            return BadRequest("User not properly provisioned");

        var updated = await _userService.UpdateProfileAsync(userId, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateUserProfileRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetLocalUserId(out var userId))
            return BadRequest("User not properly provisioned");

        if (userId != id)
            return Forbid();

        var updated = await _userService.UpdateProfileAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    private bool TryGetLocalUserId(out Guid userId)
    {
        var localUserIdClaim = User.FindFirstValue("local_user_id");
        return Guid.TryParse(localUserIdClaim, out userId);
    }
}
