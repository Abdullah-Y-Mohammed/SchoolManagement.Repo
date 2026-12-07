using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Academic.AcademicYears;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using System.Security.Claims;

namespace SchoolManagementAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class AcademicYearsController : ControllerBase
    {
        private readonly IAcademicYearService _academicYearService;
        public AcademicYearsController(IAcademicYearService academicYearService)
        {
            _academicYearService = academicYearService;
        }


        [HttpGet(Name = "GetAllAcademicYears")]
        public async Task<ActionResult<List<AcademicYearDto>>> GetAll(CancellationToken ct)
        {
            var academicYears = await _academicYearService.GetAllAsync(ct);
            return Ok(academicYears);
        }


        [HttpGet("{id:int}", Name = "GetAcademicYearById")]
        public async Task<ActionResult<AcademicYearDto>> GetById(int id, CancellationToken ct)
        {
            var academicYear = await _academicYearService.GetByIdAsync(id, ct);
            return Ok(academicYear);
        }

        [HttpPost(Name = "CreateAcademicYear")]
        public async Task<ActionResult<AcademicYearDto>> Create([FromBody]CreateAcademicYearDto dto,CancellationToken ct = default)
        {
            var academicyear = await _academicYearService.CreateAsync(dto,ct);
            return CreatedAtAction(nameof(GetById), new { id = academicyear.AcademicYearId }, academicyear);
        }

        [HttpGet("active", Name = "GetActiveAcademicYear")]
        public async Task<ActionResult<AcademicYearDto>> GetActive(CancellationToken ct)
        {
            var activeAcademicYear = await _academicYearService.GetActiveAsync(ct);
            return Ok(activeAcademicYear);
        }

       
        [HttpPut("{id:int}",Name ="UpdateAcademicYear")]
        public async Task<ActionResult<AcademicYearDto>> Update([FromRoute]int id, [FromBody]UpdateAcademicYearDto dto, CancellationToken ct) =>
        Ok(await _academicYearService.UpdateAsync(id, dto, ct));

        [HttpPut("{id:int}/activate",Name = "Activate")]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            await _academicYearService.ActivateAsync(id, ct);
            return NoContent();
        }

        [HttpPut("{id:int}/deactivate",Name = "Deactivate")]
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
        {
            await _academicYearService.DeactivateAsync(id, ct);
            return NoContent();
        }

        [HttpDelete("{id:int}",Name ="Delete")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _academicYearService.DeleteAsync(id, ct);
            return NoContent();
        }

    }
}
