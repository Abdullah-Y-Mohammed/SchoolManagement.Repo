using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class AttendanceSession
{
    public int AttendanceSessionId { get; set; }

    public int WeeklyScheduleId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public int TeacherId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();

    public virtual Teacher Teacher { get; set; } = null!;

    public virtual WeeklySchedule WeeklySchedule { get; set; } = null!;
}
