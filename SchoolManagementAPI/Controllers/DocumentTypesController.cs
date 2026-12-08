using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.EnrollmentDocuments;
using SchoolManagement.BL.Services;
using Microsoft.AspNetCore.Authorization;
using SchoolManagement.BL.Security;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class DocumentTypesController : ControllerBase
    {
        private readonly IDocumentTypeService _service;

        public DocumentTypesController(IDocumentTypeService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetAllDocumentTypes")]
        public async Task<ActionResult<List<DocumentTypeDto>>> GetAll(
            CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}", Name = "GetDocumentTypeById")]
        public async Task<ActionResult<DocumentTypeDto>> GetById(
            byte id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);
            return Ok(result);
        }

        [HttpPost(Name = "CreateDocumentType")]
        public async Task<ActionResult<DocumentTypeDto>> Create(
            DocumentTypeCreateDto dto, CancellationToken ct)
        {
            var result = await _service.CreateAsync(dto, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.DocumentTypeId },
                result);
        }

        [HttpPut("{id:int}", Name = "UpdateDocumentType")]
        public async Task<ActionResult<DocumentTypeDto>> Update(
            byte id, DocumentTypeUpdateDto dto, CancellationToken ct)
        {
            var result = await _service.UpdateAsync(id, dto, ct);
            return Ok(result);
        }

        [HttpDelete("{id:int}", Name = "DeleteDocumentType")]
        public async Task<IActionResult> Delete(
            byte id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
