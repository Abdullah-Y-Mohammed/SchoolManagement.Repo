using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.BL.DTOs.WeeklyScheduleDTO;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;

[ApiController]
[Route("api/weekly-schedules")]
[Authorize(Roles =AppRoles.Admin)]
public class WeeklySchedulesController(IWeeklyScheduleService scheduleService) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WeeklyScheduleDto>> GetById(int id, CancellationToken ct) =>
        Ok(await scheduleService.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<WeeklyScheduleDto>> Create(CreateWeeklyScheduleDto dto, CancellationToken ct)
    {
        var schedule = await scheduleService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = schedule.ScheduleId }, schedule);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WeeklyScheduleDto>> Update(int id, UpdateWeeklyScheduleDto dto, CancellationToken ct) =>
        Ok(await scheduleService.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await scheduleService.DeleteAsync(id, ct);
        return NoContent();
    }
}