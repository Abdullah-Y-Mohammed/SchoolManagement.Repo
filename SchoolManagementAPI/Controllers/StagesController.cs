using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.Stages;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

namespace SchoolManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = AppRoles.Admin)]
    public class StagesController : ControllerBase
    {
        private readonly StageService stageService;
        public StagesController(StageService stageService)
        {
            this.stageService = stageService;
        }
        [HttpGet(Name = "GetAllStages")]
        public async Task<ActionResult<List<StageDto>>> GetAll(CancellationToken ct)
            => await stageService.GetAllAsync(ct);
        [HttpGet("{id}", Name = "GetStageById")]
        public async Task<ActionResult<StageDto>> GetById(byte id, CancellationToken ct)
            => await stageService.GetByIdAsync(id, ct);
        [HttpPost(Name = "CreateStage")]
        public async Task<ActionResult<StageDto>> Create(CreateStageDto request, CancellationToken ct)
        {
            var created = await stageService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.StageId }, created);
        }
        [HttpPut("{id}", Name = "UpdateStage")]
        public async Task<ActionResult<StageDto>> Update(byte id, UpdateStageDto request, CancellationToken ct)
            => await stageService.UpdateAsync(id, request, ct);
        [HttpDelete("{id}", Name = "DeleteStage")]
        public async Task<ActionResult> Delete(byte id, CancellationToken ct)
        {
            await stageService.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
