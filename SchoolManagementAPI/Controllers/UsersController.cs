using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Auth;
using SchoolManagement.BL.DTOs.Common;
using SchoolManagement.BL.DTOs.Teachers;
using SchoolManagement.BL.DTOs.Users;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = AppRoles.Admin)]
    public class UsersController(IUserService users) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<ActionResult<PagedResult<UserDto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] byte? roleId,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
            => await users.GetAllAsync(
                search, roleId, isActive, page, pageSize, ct);

        [HttpGet("GetUserById")]
        public async Task<ActionResult<UserDto>> GetById(
            int id,
            CancellationToken ct)
            => await users.GetByIdAsync(id, ct);

        [HttpPost("AddNewUser")]
        public async Task<ActionResult<UserDto>> Create(
            CreateUserRequest request,
            CancellationToken ct)
        {
            var created = await users.CreateAsync(request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.UserId },
                created);
        }

        [HttpPost("CreateStudentAccount")]
        public async Task<ActionResult<UserDto>> CreateStudentAccount(
            CreateStudentAccountRequest request,
            CancellationToken ct)
        {
            var created = await users.CreateStudentAccountAsync(request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.UserId },
                created);
        }

        [HttpPost("CreateTeacherAccount")]
        public async Task<ActionResult<UserDto>> CreateTeacherAccount(
            CreateTeacherAccountRequest request,
            CancellationToken ct)
        {
            var created = await users.CreateTeacherAccountAsync(request, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.UserId },
                created);
        }

        [HttpPut("UpdateUser")]
        public async Task<ActionResult<UserDto>> Update(
            int id,
            UpdateUserRequest request,
            CancellationToken ct)
            => await users.UpdateAsync(
                id, request, User.GetUserId(), ct);

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(
            int id,
            ResetPasswordRequest request,
            CancellationToken ct)
        {
            await users.ResetPasswordAsync(id, request, ct);
            return NoContent();
        }
    }
}
