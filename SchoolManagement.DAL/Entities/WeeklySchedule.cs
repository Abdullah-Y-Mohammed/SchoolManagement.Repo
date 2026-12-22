using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class WeeklySchedule
{
    public int ScheduleId { get; set; }

    public int TeacherCourseAssignmentId { get; set; }

    public int PeriodId { get; set; }

    public byte DayOfWeek { get; set; }

    public byte SectionId { get; set; }

    public int? CreatedByUserId { get; set; }

    public int AcademicTermId { get; set; }

    public virtual AcademicTerm AcademicTerm { get; set; } = null!;

    public virtual ICollection<AttendanceSession> AttendanceSessions { get; set; } = new List<AttendanceSession>();

    public virtual User? CreatedByUser { get; set; }

    public virtual Period Period { get; set; } = null!;

    public virtual Section Section { get; set; } = null!;

    public virtual TeacherCourseAssignment TeacherCourseAssignment { get; set; } = null!;
}
