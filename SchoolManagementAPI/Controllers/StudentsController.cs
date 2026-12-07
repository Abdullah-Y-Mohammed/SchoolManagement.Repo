using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.DTOs.Students;


namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet(Name = "GetAllStudents")]
        public async Task<ActionResult<List<StudentDto>>> GetAll(CancellationToken ct)
        {
            var students = await _studentService.GetAllAsync(ct);
            return Ok(students);
        }
        [HttpGet("{id}", Name = "GetStudentById")]
        public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken ct)
        {
            var student = await _studentService.GetByIdAsync(id, ct);
            return Ok(student);
        }
        [HttpPost(Name ="CreateStudent")]
        public async Task<ActionResult<StudentDto>> Create(StudentCreateDto request, CancellationToken ct)
        {
            var createdStudent = await _studentService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = createdStudent.StudentId }, createdStudent);
        }
        [HttpPut("{id}", Name = "UpdateStudent")]
        public async Task<ActionResult<StudentDto>> Update(int id, StudentUpdateDto request, CancellationToken ct)
        {
            var updatedStudent = await _studentService.UpdateAsync(id, request, ct);
            return Ok(updatedStudent);
        }

        [HttpDelete("{id}", Name = "DeleteStudent")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _studentService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
