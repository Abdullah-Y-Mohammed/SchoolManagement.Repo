using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.BL.DTOs.Teachers;
using SchoolManagement.BL.DTOs.Common;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeachersController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        // GET api/teachers?search=ali&page=1&pageSize=20
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet(Name = "GetAllTeachers")]
        public async Task<ActionResult<PagedResult<TeacherDto>>> GetAll(
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            var result = await _teacherService.GetAllAsync(search, page, pageSize, ct);
            return Ok(result);
        }

        // GET api/teachers/5
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("{id:int}", Name = "GetTeacherById")]
        public async Task<ActionResult<TeacherDto>> GetById(
            [FromRoute] int id,
            CancellationToken ct = default)
        {
            var teacher = await _teacherService.GetByIdAsync(id, ct);
            return Ok(teacher);
        }

        [Authorize(Roles = AppRoles.Teacher + "," + AppRoles.Admin)]
        [HttpGet("GetMyProfile(Teacher)")]
        public async Task<ActionResult<TeacherDto>> GetMyProfile(CancellationToken ct =default)
        {
            var teacher = await _teacherService.GetMyProfile(ct);
            return Ok(teacher);
        }

        // GET api/teachers/by-first-name/ali
        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("by-first-name/{firstName}", Name = "GetTeacherByFirstName")]
        public async Task<ActionResult<List<TeacherDto>>> GetByFirstName(
            [FromRoute] string firstName,
            CancellationToken ct = default)
        {
            var teachers = await _teacherService.GetByFirstNameAsync(firstName, ct);
            return Ok(teachers);
        }

        // POST api/teachers
        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost(Name = "CreateTeacher")]
        public async Task<ActionResult<TeacherDto>> Create(
            [FromBody] CreateTeacherDto teacherDto,
            CancellationToken ct = default)
        {
            var teacher = await _teacherService.CreateAsync(teacherDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = teacher.TeacherId }, teacher);
        }

        // PUT api/teachers/5
        [Authorize(Roles = AppRoles.Admin)]
        [HttpPut("{id:int}", Name = "UpdateTeacher")]
        public async Task<ActionResult<TeacherDto>> Update(
            [FromRoute] int id,
            [FromBody] UpdateTeacherDto teacherDto,
            CancellationToken ct = default)
        {
            var teacher = await _teacherService.UpdateAsync(id, teacherDto, ct);
            return Ok(teacher);
        }

        // DELETE api/teachers/5
        [Authorize(Roles = AppRoles.Admin)]
        [HttpDelete("{id:int}", Name = "DeleteTeacher")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken ct = default)
        {
            await _teacherService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}