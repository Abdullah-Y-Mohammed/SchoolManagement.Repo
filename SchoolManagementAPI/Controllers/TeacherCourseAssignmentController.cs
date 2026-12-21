using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs;
using SchoolManagement.BL.DTOs.TeacherAssignment;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class TeacherCourseAssignmentController : ControllerBase
    {
        private readonly ITeacherCourseAssignmentService _service;

        public TeacherCourseAssignmentController(ITeacherCourseAssignmentService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetAllTeacherAssignmentInCourse")]
        public async Task<ActionResult<List<TeacherCourseAssignmentDTO>>> GetAllTeachersAssignments(
            CancellationToken ct = default)
        {
            return Ok(await _service.GetAllTeachersAssignmentInCourses(ct));
        }

        [HttpGet("{id:int}", Name = "GetAssignmentById")]
        public async Task<ActionResult<TeacherCourseAssignmentDTO>> GetAssignmentById(
            int id,
            CancellationToken ct = default)
        {
            return Ok(await _service.GetTeacherAssignmentById(id, ct));
        }

        [HttpPost(Name = "CreateTeacherAssignment")]
        public async Task<ActionResult<TeacherCourseAssignmentDTO>> CreateAssignment(
            CreateTeacherCourseAssignmentDTO dto,
            CancellationToken ct = default)
        {
            return Ok(await _service.CreateTeacherAssignment(dto, ct));
        }

        [HttpPut("{id:int}", Name = "UpdateAssignment")]
        public async Task<ActionResult<TeacherCourseAssignmentDTO>> UpdateAssignment(
            int id,
            UpdateTeacherCourseAssignmentDTO dto,
            CancellationToken ct = default)
        {
            return Ok(await _service.UpdateTeacherAssignment(id, dto, ct));
        }

        [HttpDelete("{id:int}", Name = "DeleteAssignment")]
        public async Task<ActionResult> DeleteAssignment(
            int id,
            CancellationToken ct = default)
        {
            await _service.DeleteTeacherAssignmentById(id);
            return NoContent();
        }
    }
}