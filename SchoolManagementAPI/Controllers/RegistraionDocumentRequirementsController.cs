using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.EnrollmentDocuments;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles =AppRoles.Admin)]
    public class RegistraionDocumentRequirementsController : ControllerBase
    {
        private readonly IRegistrationDocumentRequirementService _service;

        public RegistraionDocumentRequirementsController(
            IRegistrationDocumentRequirementService service)
        {
            _service = service;
        }

        [HttpGet(Name = "GetAllRegistrationDocumentRequirements")]
        public async Task<ActionResult<List<RegistrationDocumentRequirementDto>>>
            GetAll(CancellationToken ct)
        {
            var result = await _service.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}", Name = "GetRegistrationDocumentRequirementById")]
        public async Task<ActionResult<RegistrationDocumentRequirementDto>>
            GetById(int id, CancellationToken ct)
        {
            var result = await _service.GetByIdAsync(id, ct);
            return Ok(result);
        }

        [HttpGet("stage/{stageId:int}", Name = "GetRegistrationDocumentRequirementsByStageId")]
        public async Task<ActionResult<List<RegistrationDocumentRequirementDto>>>
            GetByStageId(byte stageId, CancellationToken ct)
        {
            var result = await _service.GetByStageIdAsync(stageId, ct);
            return Ok(result);
        }

        [HttpPost(Name = "CreateRegistrationDocumentRequirement")]
        public async Task<ActionResult<RegistrationDocumentRequirementDto>>
            Create(CreateRegistrationDocumentRequirementDto dto, CancellationToken ct)
        {
            var result = await _service.CreateAsync(dto, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.RequirementId },
                result);
        }

        [HttpPut("{id:int}", Name = "UpdateRegistrationDocumentRequirement")]
        public async Task<ActionResult<RegistrationDocumentRequirementDto>>
            Update(
                int id,
                UpdateRegistrationDocumentRequirementDto dto,
                CancellationToken ct)
        {
            var result = await _service.UpdateAsync(id, dto, ct);
            return Ok(result);
        }

        [HttpDelete("{id:int}", Name = "DeleteRegistrationDocumentRequirement")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
