using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;

public interface IPeriodService
{
    Task<List<PeriodDto>> GetAllAsync(CancellationToken ct = default);
    Task<PeriodDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PeriodDto> CreateAsync(CreatePeriodDto dto, CancellationToken ct = default);
    Task<PeriodDto> UpdateAsync(int id, UpdatePeriodDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class PeriodService : IPeriodService
{
    private readonly SchoolDbContext _context;
    private readonly ICurrentUser _current;
    public PeriodService(SchoolDbContext context, ICurrentUser current)
    {
        _context = context;
        _current = current;
    }
    public Task<List<PeriodDto>> GetAllAsync(CancellationToken ct = default) =>
        _context.Periods
            .AsNoTracking()
            .OrderBy(p => p.PeriodNumber)
            .Select(PeriodDto.Projection)
            .ToListAsync(ct);

    public async Task<PeriodDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Periods
            .AsNoTracking()
            .Where(p => p.PeriodId == id)
            .Select(PeriodDto.Projection)
            .FirstOrDefaultAsync(ct)
        ?? throw AppException.NotFound("Period not found.");

    public async Task<PeriodDto> CreateAsync(CreatePeriodDto dto, CancellationToken ct = default)
    {
        await ValidateAsync(dto.PeriodNumber, dto.StartTime, dto.EndTime, null, ct);

        var period = new Period
        {
            PeriodNumber = dto.PeriodNumber,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };

        _context.Periods.Add(period);
        await _context.SaveChangesAsync(ct);

        return await GetByIdAsync(period.PeriodId, ct);
    }

    public async Task<PeriodDto> UpdateAsync(int id, UpdatePeriodDto dto, CancellationToken ct = default)
    {
        var period = await _context.Periods.FirstOrDefaultAsync(p => p.PeriodId == id, ct)
            ?? throw AppException.NotFound("Period not found.");

        await ValidateAsync(dto.PeriodNumber, dto.StartTime, dto.EndTime, id, ct);

        period.PeriodNumber = dto.PeriodNumber;
        period.StartTime = dto.StartTime;
        period.EndTime = dto.EndTime;

        await _context.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var period = await _context.Periods.FirstOrDefaultAsync(p => p.PeriodId == id, ct)
            ?? throw AppException.NotFound("Period not found.");

        if (await _context.WeeklySchedules.AnyAsync(w => w.PeriodId == id, ct))
            throw AppException.Conflict("Period is used in the weekly schedule and cannot be deleted.");

        _context.Periods.Remove(period);
        await _context.SaveChangesAsync(ct);
    }

    private async Task ValidateAsync(
        byte number, TimeOnly start, TimeOnly end, int? excludeId, CancellationToken ct)
    {
        if (number == 0)
            throw AppException.BadRequest("Period number must be greater than zero.");

        if (start >= end)
            throw AppException.BadRequest("Start time must be before end time.");

        var others = _context.Periods.Where(p => excludeId == null || p.PeriodId != excludeId);

        if (await others.AnyAsync(p => p.PeriodNumber == number, ct))
            throw AppException.Conflict("Period number already exists.");

        if (await others.AnyAsync(p => p.StartTime < end && start < p.EndTime, ct))
            throw AppException.Conflict("Period time overlaps with another period.");


        if (await others.AnyAsync(p =>
                (p.PeriodNumber < number && p.StartTime > start) ||
                (p.PeriodNumber > number && p.StartTime < start), ct))
            throw AppException.BadRequest("Period number order does not match the time order.");
    }
}