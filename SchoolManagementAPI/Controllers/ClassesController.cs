using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Classes;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService classService;
        public ClassesController(IClassService classService)
        {
            this.classService = classService;
        }
        [HttpGet(Name = "GetAllClasses")]
        public async Task<ActionResult<List<ClassDto>>> GetAllAsync(CancellationToken ct)
        {
            var result = await classService.GetAllAsync(ct);
            return Ok(result);
        }
        [HttpGet("{id}", Name = "GetClassById")]
        public async Task<ActionResult<ClassDto>> GetByIdAsync(byte id, CancellationToken ct)
        {
            var result = await classService.GetByIdAsync(id, ct);
            return Ok(result);
        }
        [HttpPost(Name ="CreateClass")]
        public async Task<ActionResult<ClassDto>> CreateAsync(CreateClassDto request, CancellationToken ct)
        {
            var result = await classService.CreateAsync(request, ct);
            return CreatedAtRoute(
                "GetClassById",
                new { id = result.ClassId },
                result);
        }
        [HttpPut("{id}", Name = "UpdateClass")]
        public async Task<ActionResult<ClassDto>> UpdateAsync(byte id, UpdateClassDto request, CancellationToken ct)
        {
            var result = await classService.UpdateAsync(id, request, ct);
            return Ok(result);
        }
        [HttpDelete("{id}", Name = "DeleteClass")]
        public async Task<IActionResult> DeleteAsync(byte id, CancellationToken ct)
        {
            await classService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
