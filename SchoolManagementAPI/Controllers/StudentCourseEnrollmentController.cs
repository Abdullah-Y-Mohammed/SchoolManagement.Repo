using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.BL;
using SchoolManagement.BL.DTOs.Courses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class StudentCourseEnrollmentController : ControllerBase
    {
        private readonly IStudentCourseEnrollmentService _service;


        public StudentCourseEnrollmentController(IStudentCourseEnrollmentService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetAll")]

        public async Task<ActionResult<List<StudentCourseEnrollmentDTO>>> GetAllAsync(CancellationToken ct = default)
        {
            return await _service.GetAllStudentCourseEnrollmentAsync(ct);
        }

        [HttpGet("{ID:int}",Name = "GetByID")]
        public async Task<ActionResult<StudentCourseEnrollmentDTO>> GetByIDAsync(int ID,CancellationToken ct = default)
        {
            return await _service.GetStudentCourseEnrollmentByIDAsync(ID,ct);
        }

        [HttpPost(Name = "EnrollmentStudentToCourse")]
        public async Task<ActionResult<StudentCourseEnrollmentDTO>> EnrollmentStudentCourse(CreateStudentCourseEnrollmentDTO dto,CancellationToken ct = default)
        {
            var createdStudentCourseEnrollment = await _service.EntollmentStudentToCourseAsync(dto, ct);
            return CreatedAtAction(nameof(GetByIDAsync),new {id = createdStudentCourseEnrollment.StudentCourseEnrollmentId},createdStudentCourseEnrollment);
        }

        [HttpPut("{ID:int}",Name = "UpdateStudentCourseEnrollment")]
        public async Task<ActionResult<StudentCourseEnrollmentDTO>> UpdateStudentCourseEnrollment(int ID,UpdateStudentCourseEnrollmentDTO dto,CancellationToken ct = default)
        {
            var Update = await _service.UpdateStudentCourseEnrollmentAsync(ID,dto,ct);
            return Ok(Update);
        }

        [HttpDelete("{ID:int}",Name = "DeleteStudentCourseEnrollment")]
        public async Task<ActionResult> DeleteStudentCourseEnrollment(int ID,CancellationToken ct = default)
        {
            await _service.DeleteEnrollmentToCourseAsync(ID,ct);
            return NoContent();
        }

    }
}
