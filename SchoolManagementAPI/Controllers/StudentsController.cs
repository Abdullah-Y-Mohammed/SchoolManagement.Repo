using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.DTOs.Students;


namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Student)]
        [HttpGet(Name = "GetAllStudents")]
        public async Task<ActionResult<List<StudentDto>>> GetAll(CancellationToken ct)
        {
            var students = await _studentService.GetAllAsync(ct);
            return Ok(students);
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpGet("{id}", Name = "GetStudentById")]
        public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken ct)
        {
            var student = await _studentService.GetByIdAsync(id, ct);
            return Ok(student);
        }
        [Authorize(Roles = AppRoles.Student)]
        [HttpGet("GetMyProfile")]

        public async Task<ActionResult<StudentDto>> GetMyProfile(CancellationToken ct = default)
        {
            var student = await _studentService.GetMyProfile(ct);
            return Ok(student);
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpPost(Name ="CreateStudent")]
        public async Task<ActionResult<StudentDto>> Create(StudentCreateDto request, CancellationToken ct)
        {
            var createdStudent = await _studentService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = createdStudent.StudentId }, createdStudent);
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpPut("{id}", Name = "UpdateStudent")]
        public async Task<ActionResult<StudentDto>> Update(int id, StudentUpdateDto request, CancellationToken ct)
        {
            var updatedStudent = await _studentService.UpdateAsync(id, request, ct);
            return Ok(updatedStudent);
        }

        [Authorize(Roles = AppRoles.Admin)]
        [HttpDelete("{id}", Name = "DeleteStudent")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _studentService.DeleteAsync(id, ct);
            return NoContent();
        }

    }
}
