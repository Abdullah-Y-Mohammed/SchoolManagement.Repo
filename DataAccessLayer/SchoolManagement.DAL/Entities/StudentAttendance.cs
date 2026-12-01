using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class StudentAttendance
{
    public int StudentAttendanceId { get; set; }

    public int AttendanceSessionId { get; set; }

    public int StudentId { get; set; }

    public byte Status { get; set; }

    public string? Note { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual AttendanceSession AttendanceSession { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual Student Student { get; set; } = null!;
}
