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
    public class CourseOfferingController : ControllerBase
    {
        private readonly ICourseOfferingService _courseOfferingService;

        public CourseOfferingController(ICourseOfferingService courseOfferingService)
        {
            _courseOfferingService = courseOfferingService;
        }
        [HttpGet(Name = "GetAllCourseOfferings")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var courseOfferings = await _courseOfferingService.GetAllAsync(ct);
            return Ok(courseOfferings);
        }

        [HttpGet("{courseOfferingId:int}", Name = "GetCourseOfferingById")]
        public async Task<IActionResult> GetById(int courseOfferingId, CancellationToken ct)
        {
            var courseOffering = await _courseOfferingService.GetByIdAsync(courseOfferingId, ct);
            return Ok(courseOffering);
        }

        [HttpPost(Name = "CreateCourseOffering")]
        public async Task<IActionResult> Create([FromBody] CreateCourseOfferingDto dto, CancellationToken ct)
        {
            var createdCourseOffering = await _courseOfferingService.CreateCourseOfferingAsync(dto, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { courseOfferingId = createdCourseOffering.CourseOfferingId },
                createdCourseOffering);
        }

        [HttpPut("{courseOfferingId:int}", Name = "UpdateCourseOffering")]
        public async Task<IActionResult> Update(int courseOfferingId, [FromBody] UpdateCourseOfferingDto dto, CancellationToken ct)
        {
            var updatedCourseOffering = await _courseOfferingService.UpdateCourseOfferingAsync(courseOfferingId, dto, ct);
            return Ok(updatedCourseOffering);
        }

        [HttpDelete("{courseOfferingId:int}", Name = "DeleteCourseOffering")]
        public async Task<IActionResult> Delete(int courseOfferingId, CancellationToken ct)
        {
            await _courseOfferingService.DeleteAsync(courseOfferingId, ct);
            return NoContent();
        }
    }
}
