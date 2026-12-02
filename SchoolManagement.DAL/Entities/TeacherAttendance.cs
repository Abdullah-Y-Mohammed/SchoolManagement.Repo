using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class TeacherAttendance
{
    public int TeacherAttendanceId { get; set; }

    public int TeacherId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public TimeOnly? CheckInTime { get; set; }

    public TimeOnly? CheckOutTime { get; set; }

    public byte Status { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual Teacher Teacher { get; set; } = null!;
}
