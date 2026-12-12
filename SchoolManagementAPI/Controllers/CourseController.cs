using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.BL.DTOs.Courses;
using System.Data.Common;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles =AppRoles.Admin)]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }
        [HttpGet("{courseId:int}",Name = "GetCourseById")]
        public async Task<IActionResult> GetCourseById(byte courseId, CancellationToken ct)
        {
            var course = await _courseService.GetCourseByIdAsync(courseId, ct);
            return Ok(course);
        }
        [HttpPost(Name = "CreateCourse")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto dto, CancellationToken ct)
        {
            var createdCourse = await _courseService.CreateCourseAsync(dto, ct);
            return CreatedAtAction(nameof(GetCourseById), new { courseId = createdCourse.CourseId }, createdCourse);
        }
        [HttpPut("{courseId:int}",Name = "UpdateCourse")]
        public async Task<IActionResult> UpdateCourse(byte courseId, [FromBody] UpdateCourseDto dto, CancellationToken ct)
        {
            var updatedCourse = await _courseService.UpdateCourseAsync(courseId, dto, ct);
            return Ok(updatedCourse);
        }
        [HttpDelete("{courseId:int}",Name = "DeleteCourse")]
        public async Task<IActionResult> DeleteCourse(byte courseId, CancellationToken ct)
        {
            await _courseService.DeleteCourseAsync(courseId, ct);
            return NoContent();
        }
    }
}
