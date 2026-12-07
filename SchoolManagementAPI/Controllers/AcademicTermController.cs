using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Academic.AcademicTerms;
using SchoolManagement.BL.DTOs.Academic.AcademicYears;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using System.Security.Claims;

namespace SchoolManagementAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class AcademicTermController : ControllerBase
    {
        private readonly IAcademicTermService _academictermservice;

        public AcademicTermController(IAcademicTermService academictermservice)
        {
            _academictermservice = academictermservice;
        }

        [HttpGet(Name ="GetAll")]
        public async Task<ActionResult<List<AcademicTermDto>>> GetAll(CancellationToken ct = default)
        {
            var academicterms = await _academictermservice.GetAllAsync(ct);
            return Ok(academicterms);
        }
        [HttpGet("{id:int}",Name ="GetById")]
        public async Task<ActionResult<AcademicTermDto>> GetById(int id)
        {
             return Ok(await _academictermservice.GetByIdAsync(id)); 
            
        }

        [HttpPost(Name = "CreateTerm")]
        public async Task<ActionResult<AcademicTermDto>> Create(CreateAcademicTermDto dto,CancellationToken ct = default)
        {

                var academictermcreated = await _academictermservice.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = academictermcreated.AcademicTermId }, academictermcreated);
        }

        [HttpPut("{id:int}",Name = "UpdateTerm")]
        public async Task<ActionResult<AcademicTermDto>> Update(int id, UpdateAcademicTermDto dto)
        {
             return Ok(await _academictermservice.UpdateAsync(id, dto)); 
        }

        [HttpDelete("{id:int}",Name ="DeleteTerm")]
        public async Task<IActionResult> Delete(int id)
        {

                await _academictermservice.DeleteAsync(id);
            return NoContent();
        }
    }
}

