using SchoolManagement.BL.DTOs.Users;
using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace SchoolManagement.BL.DTOs.Attendance
{
    public class AttendanceSessionDto
    {
        public int AttendanceSessionId { get; set; }
        public int WeeklyScheduleId { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = null!;
        public int SectionId { get; set; }
        public int AcademicTermId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedByUserId { get; set; }

        public static readonly Expression<Func<AttendanceSession, AttendanceSessionDto>> Projection = a => new AttendanceSessionDto
        {
            AttendanceSessionId = a.AttendanceSessionId,
            WeeklyScheduleId = a.WeeklyScheduleId,
            AttendanceDate = a.AttendanceDate,
            TeacherId = a.TeacherId,
            TeacherName = a.Teacher.FirstName + " " + a.Teacher.LastName,
            SectionId = a.WeeklySchedule.SectionId,
            AcademicTermId = a.WeeklySchedule.AcademicTermId,
            CreatedAt = a.CreatedAt,
            CreatedByUserId = a.CreatedByUserId,
        };
    }
    public class CreateAttendanceSessionDto
    {
        [Required]
        public int WeeklyScheduleId { get; set; }

        [Required]
        public DateOnly AttendanceDate { get; set; }
    }

    public class UpdateAttendanceSessionDto
    {
        [Required]
        public DateOnly AttendanceDate { get; set; }
    }

}
