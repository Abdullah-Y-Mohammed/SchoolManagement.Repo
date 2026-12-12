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
    public class ClassCourseController : ControllerBase
    {
        private readonly IClassCourseService _classCourseService;

        public ClassCourseController(IClassCourseService classCourseService)
        {
            _classCourseService = classCourseService;
        }

        [HttpGet(Name = "GetAllClassCourses")]

        public async Task<IActionResult> GetAllClassCourses(CancellationToken ct)
        {
            var classCourses = await _classCourseService.GetAllAsync(ct);
            return Ok(classCourses);
        }

        [HttpGet("{classCourseId:int}", Name = "GetClassCourseById")]
        public async Task<IActionResult> GetClassCourseById(int classCourseId, CancellationToken ct)
        {
            var classCourse = await _classCourseService.GetByIdAsync(classCourseId, ct);
            if (classCourse == null)
            {
                return NotFound();
            }
            return Ok(classCourse);
        }

        [HttpPost(Name = "CreateClassCourse")]
        public async Task<IActionResult> CreateClassCourse([FromBody] CreateClassCourseDto dto, CancellationToken ct)
        {
            var createdClassCourse = await _classCourseService.CreateClassCourseAsync(dto, ct);
            return CreatedAtAction(nameof(GetClassCourseById), new { classCourseId = createdClassCourse.ClassCourseId }, createdClassCourse);
        }

        [HttpPut("{classCourseId:int}", Name = "UpdateClassCourse")]
        public async Task<IActionResult> UpdateClassCourse(int classCourseId, [FromBody] UpdateClassCourseDto dto, CancellationToken ct)
        {
            var updatedClassCourse = await _classCourseService.UpdateAsync(classCourseId, dto, ct);
            if (updatedClassCourse == null)
            {
                return NotFound();
            }
            return Ok(updatedClassCourse);
        }

        [HttpDelete("{classCourseId:int}", Name = "DeleteClassCourse")]
        public async Task<IActionResult> DeleteClassCourse(int classCourseId, CancellationToken ct)
        {
            await _classCourseService.DeleteAsync(classCourseId, ct);
            return NoContent();
        }
    }
}
