using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.WeeklyScheduleDTO;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.Services
{
    public interface IWeeklyScheduleService
    {
        Task<WeeklyScheduleDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<WeeklyScheduleDto> CreateAsync(CreateWeeklyScheduleDto dto, CancellationToken ct = default);
        Task<WeeklyScheduleDto> UpdateAsync(int id, UpdateWeeklyScheduleDto dto, CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }

    public class WeeklyScheduleService(SchoolDbContext context, ICurrentUser currentUser) : IWeeklyScheduleService
    {
        private readonly SchoolDbContext _context = context;
        private readonly ICurrentUser _currentUser = currentUser;

        public async Task<WeeklyScheduleDto> GetByIdAsync(int id, CancellationToken ct = default) =>
            await _context.WeeklySchedules
                .AsNoTracking()
                .Where(w => w.ScheduleId == id)
                .Select(WeeklyScheduleDto.Projection)
                .FirstOrDefaultAsync(ct)
            ?? throw AppException.NotFound("Schedule not found.");

        public async Task<WeeklyScheduleDto> CreateAsync(CreateWeeklyScheduleDto dto, CancellationToken ct = default)
        {
            var termId = await ValidateAsync(dto, null, ct);

            var schedule = new WeeklySchedule
            {
                TeacherCourseAssignmentId = dto.TeacherCourseAssignmentId,
                PeriodId = dto.PeriodId,
                SectionId = dto.SectionId,
                DayOfWeek = (byte)dto.DayOfWeek,
                AcademicTermId = termId,
                CreatedByUserId = _currentUser.UserId
            };

            _context.WeeklySchedules.Add(schedule);
            await _context.SaveChangesAsync(ct);

            return await GetByIdAsync(schedule.ScheduleId, ct);
        }

        public async Task<WeeklyScheduleDto> UpdateAsync(int id, UpdateWeeklyScheduleDto dto, CancellationToken ct = default)
        {
            var schedule = await _context.WeeklySchedules.FirstOrDefaultAsync(w => w.ScheduleId == id, ct)
                ?? throw AppException.NotFound("Schedule not found.");

            await EnsureNoAttendanceAsync(id, ct);

            var termId = await ValidateAsync(dto, id, ct);

            schedule.TeacherCourseAssignmentId = dto.TeacherCourseAssignmentId;
            schedule.PeriodId = dto.PeriodId;
            schedule.SectionId = dto.SectionId;
            schedule.DayOfWeek = (byte)dto.DayOfWeek;
            schedule.AcademicTermId = termId;

            await _context.SaveChangesAsync(ct);

            return await GetByIdAsync(id, ct);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var schedule = await _context.WeeklySchedules.FirstOrDefaultAsync(w => w.ScheduleId == id, ct)
                ?? throw AppException.NotFound("Schedule not found.");

            await EnsureNoAttendanceAsync(id, ct);

            _context.WeeklySchedules.Remove(schedule);
            await _context.SaveChangesAsync(ct);
        }

        private async Task EnsureNoAttendanceAsync(int id, CancellationToken ct)
        {
            if (await _context.WeeklySchedules.AnyAsync(w => w.ScheduleId == id && w.AttendanceSessions.Any(), ct))
                throw AppException.Conflict("Schedule has attendance records and cannot be changed or deleted.");
        }

        // تُرجع رقم الفصل الدراسي الخاص بالمادة المسندة
        private async Task<int> ValidateAsync(CreateWeeklyScheduleDto dto, int? excludeId, CancellationToken ct)
        {
            ValidateWorkingDay(dto.DayOfWeek);

            var assignment = await _context.TeacherCourseAssignments
                .Where(a => a.TeacherCourseAssignmentId == dto.TeacherCourseAssignmentId)
                .Select(a => new
                {
                    a.TeacherId,
                    a.CourseOffering.AcademicTermId,
                    a.CourseOffering.ClassCourse.ClassId
                })
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Teacher assignment not found.");

            var section = await _context.Sections
                .Where(s => s.SectionId == dto.SectionId)
                .Select(s => new { s.ClassId })
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Section not found.");

            if (!await _context.Periods.AnyAsync(p => p.PeriodId == dto.PeriodId, ct))
                throw AppException.NotFound("Period not found.");

            if (section.ClassId != assignment.ClassId)
                throw AppException.BadRequest("Section does not belong to the course's class.");

            var day = (byte)dto.DayOfWeek;

            var sameSlot = _context.WeeklySchedules.Where(w =>
                w.AcademicTermId == assignment.AcademicTermId &&
                w.DayOfWeek == day &&
                w.PeriodId == dto.PeriodId &&
                (excludeId == null || w.ScheduleId != excludeId));

            if (await sameSlot.AnyAsync(w => w.SectionId == dto.SectionId, ct))
                throw AppException.Conflict("Section already has a lesson in this period.");

            if (await sameSlot.AnyAsync(w => w.TeacherCourseAssignment.TeacherId == assignment.TeacherId, ct))
                throw AppException.Conflict("Teacher already has a lesson in this period.");

            return assignment.AcademicTermId;
        }

        // لاحقاً تُستبدل بالقراءة من جدول WorkingDays
        private static void ValidateWorkingDay(enDayOfWeek day)
        {
            if (day < enDayOfWeek.Sunday || day > enDayOfWeek.Thursday)
                throw AppException.BadRequest("This day is not a working day.");
        }
    }
}