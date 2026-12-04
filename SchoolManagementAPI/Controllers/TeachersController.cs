using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.BL.DTOs.Teachers;
using SchoolManagement.BL.DTOs.Common;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _teacherService;
        
        public TeachersController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet("Get All Teachers")]
        public async Task<ActionResult<PagedResult<TeacherDto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var result = await _teacherService.GetAllAsync(
                search, page, pageSize, ct);

            return Ok(result);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TeacherDto>> GetById(
        [FromRoute] int id,
        CancellationToken ct = default)
        {
            var teacher = await _teacherService.GetByIdAsync(id, ct);
            return Ok(teacher);
        }

        [HttpGet("Get Teacher by First Name/{firstName}")]
        public async Task<ActionResult<List<TeacherDto>>> GetByFirstName(
    [FromQuery] string firstName,
    CancellationToken ct = default)
        {
            var teachers = await _teacherService.GetByFirstNameAsync(firstName, ct);
            return Ok(teachers);
        }

        [HttpPost("Create Teacher")]
        public async Task<ActionResult<TeacherDto>> Create([FromBody] CreateTeacherDto teacherDto, CancellationToken ct = default)
        {
            var teacher = await _teacherService.CreateAsync(teacherDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = teacher.TeacherId }, teacher);
        }
        [HttpPut("Update Teacher")]
        public async Task<ActionResult<TeacherDto>> Update([FromRoute] int id, [FromBody] UpdateTeacherDto teacherDto, CancellationToken ct = default)
        {
            var teacher = await _teacherService.UpdateAsync(id, teacherDto, ct);
            return Ok(teacher);
        }

        [HttpDelete("Delete Teacher")]
        public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken ct = default)
        {
            await _teacherService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
