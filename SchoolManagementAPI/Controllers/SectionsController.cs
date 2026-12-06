using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Sections;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SectionsController : ControllerBase
    {
        private readonly ISectionService _sectionService;
        public SectionsController(ISectionService sectionService)
        {
            _sectionService = sectionService;
        }
        [HttpGet(Name = "GetAllSections")]
        public async Task<ActionResult<List<SectionDto>>> GetAll(CancellationToken ct)
            => await _sectionService.GetAllAsync(ct);
        [HttpGet("{id}", Name = "GetSectionById")]
        public async Task<ActionResult<SectionDto>> GetById(byte id, CancellationToken ct)
            => await _sectionService.GetByIdAsync(id, ct);
        [HttpPost(Name = "CreateSection")]
        public async Task<ActionResult<SectionDto>> Create(CreateSectionDto request, CancellationToken ct)
        {
            var created = await _sectionService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.SectionId }, created);
        }
        [HttpPut("{id}", Name = "UpdateSection")]
        public async Task<ActionResult<SectionDto>> Update(byte id, UpdateSectionDto request, CancellationToken ct)
            => await _sectionService.UpdateAsync(id, request, ct);
        [HttpDelete("{id}", Name = "DeleteSection")]
        public async Task<IActionResult> Delete(byte id, CancellationToken ct)
        {
            await _sectionService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
