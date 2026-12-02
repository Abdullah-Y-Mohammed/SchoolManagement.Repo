using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = AppRoles.Admin)]
    public class UsersController(IUserService users) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<UserDto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] byte? roleId,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
            => await users.GetAllAsync(search, roleId, isActive, page, pageSize, ct);

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken ct)
            => await users.GetByIdAsync(id, ct);

        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(CreateUserRequest request, CancellationToken ct)
        {
            var created = await users.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDto>> Update(int id, UpdateUserRequest request, CancellationToken ct)
            => await users.UpdateAsync(id, request, User.GetUserId(), ct);

        [HttpPost("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request, CancellationToken ct)
        {
            await users.ResetPasswordAsync(id, request, ct);
            return NoContent();
        }
    }
}
