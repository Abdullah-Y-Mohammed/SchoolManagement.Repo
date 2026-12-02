using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{

    [ApiController]
    [Route("api/roles")]
    [Authorize(Roles = AppRoles.Admin)]
    public class RolesController(IRoleService roles) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<RoleDto>>> GetAll(CancellationToken ct)
            => await roles.GetAllAsync(ct);

        [HttpPost]
        public async Task<ActionResult<RoleDto>> Create(RoleRequest request, CancellationToken ct)
        {
            var created = await roles.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetAll), new { }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RoleDto>> Update(byte id, RoleRequest request, CancellationToken ct)
            => await roles.UpdateAsync(id, request, ct);

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(byte id, CancellationToken ct)
        {
            await roles.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
