using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Fees;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class FeeStructureController : ControllerBase
    {
        private readonly IFeeStructureService _feeStructureService;

        public FeeStructureController(IFeeStructureService feeStructureService)
        {
            _feeStructureService = feeStructureService;
        }
        [HttpGet(Name ="GetAllFeeStructures")]
        public async Task<ActionResult<List<FeeStructureDto>>> GetAll(
        [FromQuery] int? academicYearId, [FromQuery] byte? classId, CancellationToken ct)
        => Ok(await _feeStructureService.GetAllAsync(academicYearId, classId, ct));

        [HttpGet("{feeStructureId:int}", Name = "GetFeeStructureById")]
        public async Task<ActionResult<FeeStructureDto>> GetById(int feeStructureId, CancellationToken ct)
            => Ok(await _feeStructureService.GetByIdAsync(feeStructureId, ct));

        [HttpPost(Name = "CreateFeeStructure")]
        public async Task<ActionResult<FeeStructureDto>> Create(
            FeeStructureCreateDto dto, CancellationToken ct)
        {
            var created = await _feeStructureService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById),
                new { feeStructureId = created.FeeStructureId }, created);
        }

        [HttpPut("{feeStructureId:int}", Name = "UpdateFeeStructure")]
        public async Task<ActionResult<FeeStructureDto>> Update(
            int feeStructureId, FeeStructureUpdateDto dto, CancellationToken ct)
            => Ok(await _feeStructureService.UpdateAsync(feeStructureId, dto, ct));

        [HttpDelete("{feeStructureId:int}", Name = "DeleteFeeStructure")]
        public async Task<IActionResult> Delete(int feeStructureId, CancellationToken ct)
        {
            await _feeStructureService.DeleteAsync(feeStructureId, ct);
            return NoContent();
        }
    }
}
