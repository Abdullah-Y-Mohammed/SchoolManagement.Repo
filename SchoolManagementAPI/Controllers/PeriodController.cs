using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.Security;

[ApiController]
[Route("api/periods")]
[Authorize(Roles = AppRoles.Admin)]
public class PeriodsController(IPeriodService periodService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PeriodDto>>> GetAll(CancellationToken ct) =>
        Ok(await periodService.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PeriodDto>> GetById(int id, CancellationToken ct) =>
        Ok(await periodService.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<PeriodDto>> Create(CreatePeriodDto dto, CancellationToken ct)
    {
        var period = await periodService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = period.PeriodId }, period);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PeriodDto>> Update(int id, UpdatePeriodDto dto, CancellationToken ct) =>
        Ok(await periodService.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await periodService.DeleteAsync(id, ct);
        return NoContent();
    }
}