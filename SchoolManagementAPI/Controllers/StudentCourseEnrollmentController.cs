
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.BL.DTOs.Courses;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class StudentCourseEnrollmentController : ControllerBase
    {
        private readonly IStudentCourseEnrollmentService _service;

        public StudentCourseEnrollmentController(
            IStudentCourseEnrollmentService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetAllStudentCourseEnrollments")]
        public async Task<ActionResult<List<StudentCourseEnrollmentDTO>>> GetAllAsync(
            CancellationToken ct = default)
        {
            return Ok(await _service.GetAllStudentCourseEnrollmentAsync(ct));
        }

        [HttpGet("{id:int}", Name = "GetStudentCourseEnrollmentById")]
        public async Task<ActionResult<StudentCourseEnrollmentDTO>> GetByIDAsync(
            int id, CancellationToken ct = default)
        {
            return Ok(await _service.GetStudentCourseEnrollmentByIDAsync(id, ct));
        }

        [HttpPost(Name = "EnrollmentStudentToCourse")]
        public async Task<ActionResult<StudentCourseEnrollmentDTO>> EnrollmentStudentCourse(
            CreateStudentCourseEnrollmentDTO dto,
            CancellationToken ct = default)
        {
            var createdStudentCourseEnrollment =
                await _service.EntollmentStudentToCourseAsync(dto, ct);

            return CreatedAtRoute(
                "GetStudentCourseEnrollmentById",
                new { id = createdStudentCourseEnrollment.StudentCourseEnrollmentId },
                createdStudentCourseEnrollment);
        }

        [HttpPut("{id:int}", Name = "UpdateStudentCourseEnrollment")]
        public async Task<ActionResult<StudentCourseEnrollmentDTO>> UpdateStudentCourseEnrollment(
            int id,
            UpdateStudentCourseEnrollmentDTO dto,
            CancellationToken ct = default)
        {
            var updated = await _service.UpdateStudentCourseEnrollmentAsync(id, dto, ct);
            return Ok(updated);
        }

        [HttpDelete("{id:int}", Name = "DeleteStudentCourseEnrollment")]
        public async Task<IActionResult> DeleteStudentCourseEnrollment(
            int id, CancellationToken ct = default)
        {
            await _service.DeleteEnrollmentToCourseAsync(id, ct);
            return NoContent();
        }
    }
}
