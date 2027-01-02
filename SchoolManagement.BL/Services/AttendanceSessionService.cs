using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.DAL.Data;
using SchoolManagement.BL.DTOs.Attendance;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.Services;


public interface IAttendanceSessionService
{
    Task<List<AttendanceSessionDto>> GetAllAsync(
        CancellationToken ct = default);

    Task<AttendanceSessionDto> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<List<AttendanceSessionDto>> GetMySessionsAsync(
        CancellationToken ct = default);

    Task<AttendanceSessionDto> CreateAsync(
        CreateAttendanceSessionDto dto,
        CancellationToken ct = default);

    Task<AttendanceSessionDto> UpdateAsync(
        int id,
        UpdateAttendanceSessionDto dto,
        CancellationToken ct = default);

    Task DeleteAsync(
        int id,
        CancellationToken ct = default);
}

public class AttendanceSessionService : IAttendanceSessionService
{
    private readonly SchoolDbContext _db;
    private readonly ICurrentUser _current;

    public AttendanceSessionService(
        SchoolDbContext db,
        ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    private async Task<int> GetMyTeacherIdAsync(
        CancellationToken ct)
    {
        var teacherId = await _db.Teachers
            .Where(t => t.UserId == _current.UserId)
            .Select(t => (int?)t.TeacherId)
            .FirstOrDefaultAsync(ct);

        return teacherId ??
            throw AppException.Forbidden("Teacher account not found.");
    }

    public async Task<List<AttendanceSessionDto>> GetAllAsync(
        CancellationToken ct = default)
    {
        return await _db.AttendanceSessions
            .AsNoTracking()
            .Select(AttendanceSessionDto.Projection)
            .ToListAsync(ct);
    }

    public async Task<List<AttendanceSessionDto>> GetMySessionsAsync(
        CancellationToken ct = default)
    {
        var teacherId = await GetMyTeacherIdAsync(ct);

        return await _db.AttendanceSessions
            .AsNoTracking()
            .Where(x => x.TeacherId == teacherId)
            .Select(AttendanceSessionDto.Projection)
            .ToListAsync(ct);
    }

    public async Task<AttendanceSessionDto> GetByIdAsync(
    int id,
    CancellationToken ct = default)
    {
        return await _db.AttendanceSessions
            .AsNoTracking()
            .Where(x => x.AttendanceSessionId == id)
            .Select(AttendanceSessionDto.Projection)
            .FirstOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Attendance session not found.");
    }

    public async Task<AttendanceSessionDto> CreateAsync(
        CreateAttendanceSessionDto dto,
        CancellationToken ct = default)
    {
        var teacherId = await GetMyTeacherIdAsync(ct);

        var schedule = await _db.WeeklySchedules
            .Where(x => x.ScheduleId == dto.WeeklyScheduleId)
            .Select(x => new
            {
                x.ScheduleId,
                x.DayOfWeek,
                x.SectionId,
                x.AcademicTermId,
                x.TeacherCourseAssignment.TeacherId,
                AcademicTermStartDate = x.AcademicTerm.StartDate,
                AcademicTermEndDate = x.AcademicTerm.EndDate
            })
            .FirstOrDefaultAsync(ct) ?? throw AppException.NotFound("Weekly schedule not found.");

        if (schedule.TeacherId != teacherId)
            throw AppException.Forbidden(
                "This schedule does not belong to you.");

        if ((byte)dto.AttendanceDate.DayOfWeek != schedule.DayOfWeek)
            throw AppException.BadRequest(
                "Attendance date does not match the schedule day.");
       
        if (dto.AttendanceDate < schedule.AcademicTermStartDate ||
            dto.AttendanceDate > schedule.AcademicTermEndDate)
        {
            throw AppException.BadRequest(
                "Attendance date is outside the academic term.");
        }

        var exists = await _db.AttendanceSessions.AnyAsync(
            x => x.WeeklyScheduleId == dto.WeeklyScheduleId &&
                 x.AttendanceDate == dto.AttendanceDate, ct);

        if (exists)
            throw AppException.Conflict(
                "Attendance session already exists.");

        var entity = new AttendanceSession
        {
            WeeklyScheduleId = dto.WeeklyScheduleId,
            AttendanceDate = dto.AttendanceDate,
            TeacherId = teacherId,
            CreatedByUserId = _current.UserId
        };

        _db.AttendanceSessions.Add(entity);

        await _db.SaveChangesAsync(ct);

        return await _db.AttendanceSessions
            .Where(x => x.AttendanceSessionId == entity.AttendanceSessionId)
            .Select(AttendanceSessionDto.Projection)
            .FirstAsync(ct);
    }

    public async Task<AttendanceSessionDto> UpdateAsync(
    int id,
    UpdateAttendanceSessionDto dto,
    CancellationToken ct = default)
    {
        var teacherId = await GetMyTeacherIdAsync(ct);

        var entity = await _db.AttendanceSessions
                .FirstOrDefaultAsync(x => x.AttendanceSessionId == id, ct)
                ?? throw AppException.NotFound("Attendance session not found.");

        if (entity.TeacherId != teacherId)
            throw AppException.Forbidden(
                "You cannot modify this attendance session.");

        var schedule = await _db.WeeklySchedules
            .Where(x => x.ScheduleId == entity.WeeklyScheduleId)
            .Select(x => new
            {
                x.DayOfWeek,
                x.AcademicTerm.StartDate,
                x.AcademicTerm.EndDate
            })
            .FirstOrDefaultAsync(ct)?? throw AppException.NotFound("Weekly schedule not found.");

        if ((byte)dto.AttendanceDate.DayOfWeek != schedule.DayOfWeek)
            throw AppException.BadRequest(
                "Attendance date does not match the schedule day.");

        if (dto.AttendanceDate < schedule.StartDate ||
            dto.AttendanceDate > schedule.EndDate)
        {
            throw AppException.BadRequest(
                "Attendance date is outside the academic term.");
        }

        var duplicate = await _db.AttendanceSessions.AnyAsync(
            x => x.AttendanceSessionId != id &&
                 x.WeeklyScheduleId == entity.WeeklyScheduleId &&
                 x.AttendanceDate == dto.AttendanceDate, ct);

        if (duplicate)
            throw AppException.Conflict(
                "Attendance session already exists.");

        entity.AttendanceDate = dto.AttendanceDate;

        await _db.SaveChangesAsync(ct);

        return await _db.AttendanceSessions
            .Where(x => x.AttendanceSessionId == id)
            .Select(AttendanceSessionDto.Projection)
            .FirstAsync(ct);
    }
    public async Task DeleteAsync(
    int id,
    CancellationToken ct = default)
    {
        var teacherId = await GetMyTeacherIdAsync(ct);

        var entity = await _db.AttendanceSessions
            .FirstOrDefaultAsync(
                x => x.AttendanceSessionId == id, ct)?? throw AppException.NotFound("Attendance session not found.");

        if (entity.TeacherId != teacherId)
            throw AppException.Forbidden(
                "You cannot delete this attendance session.");

        var hasStudentAttendances = await _db.StudentAttendances
            .AnyAsync(
                x => x.AttendanceSessionId == id, ct);

        if (hasStudentAttendances)
            throw AppException.Conflict(
                "Cannot delete a session containing student attendance records.");

        _db.AttendanceSessions.Remove(entity);

        await _db.SaveChangesAsync(ct);
    }
}