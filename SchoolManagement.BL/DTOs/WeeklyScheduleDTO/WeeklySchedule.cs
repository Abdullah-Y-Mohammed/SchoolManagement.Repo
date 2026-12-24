using SchoolManagement.BL.Enums;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using SchoolManagement.DAL.Entities;


namespace SchoolManagement.BL.DTOs.WeeklyScheduleDTO
{
    public class CreateWeeklyScheduleDto
    {
        [Range(1, int.MaxValue)]
        public required int TeacherCourseAssignmentId { get; set; }

        [Range(1, int.MaxValue)]
        public required int PeriodId { get; set; }

        [Range(1, byte.MaxValue)]
        public required byte SectionId { get; set; }

        [EnumDataType(typeof(enDayOfWeek))]
        public required enDayOfWeek DayOfWeek { get; set; }
    }

    public class WeeklyScheduleDto
    {
        public int ScheduleId { get; set; }
        public int TeacherCourseAssignmentId { get; set; }
        public int TeacherId { get; set; }
        public byte SectionId { get; set; }
        public int AcademicTermId { get; set; }
        public enDayOfWeek DayOfWeek { get; set; }
        public int PeriodId { get; set; }
        public byte PeriodNumber { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public static Expression<Func<WeeklySchedule, WeeklyScheduleDto>> Projection => w => new WeeklyScheduleDto
        {
            ScheduleId = w.ScheduleId,
            TeacherCourseAssignmentId = w.TeacherCourseAssignmentId,
            TeacherId = w.TeacherCourseAssignment.TeacherId,
            SectionId = w.SectionId,
            AcademicTermId = w.AcademicTermId,
            DayOfWeek = (enDayOfWeek)w.DayOfWeek,
            PeriodId = w.PeriodId,
            PeriodNumber = w.Period.PeriodNumber,
            StartTime = w.Period.StartTime,
            EndTime = w.Period.EndTime
        };
    }
    public class UpdateWeeklyScheduleDto : CreateWeeklyScheduleDto { }
}
