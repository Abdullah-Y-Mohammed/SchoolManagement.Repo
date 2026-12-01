using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string SecondName { get; set; } = null!;

    public string ThirdName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public byte Gender { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual ICollection<AttendanceSession> AttendanceSessions { get; set; } = new List<AttendanceSession>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<TeacherAttendance> TeacherAttendances { get; set; } = new List<TeacherAttendance>();

    public virtual ICollection<TeacherCourseAssignment> TeacherCourseAssignments { get; set; } = new List<TeacherCourseAssignment>();

    public virtual User User { get; set; } = null!;
}
