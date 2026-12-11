using System;
using System.ComponentModel.DataAnnotations;


namespace SchoolManagement.BL.DTOs.Courses
{
    public class ClassCourseDto
    {
            public int ClassCourseId { get; set; }

            public byte CourseId { get; set; }

            public string CourseName { get; set; } = null!;
            public byte ClassId { get; set; }
            public string ClassName { get; set; } = null!;
            public string Code { get; set; } = null!;

            public string? Description { get; set; }

            public bool IsActive { get; set; }

            public string? CreatedByUserName { get; set; }
     }

    public class CreateClassCourseDto
    {
        [Required, Range(1, byte.MaxValue)] public byte? CourseId { get; set; }
        [Required, Range(1, byte.MaxValue)] public byte? ClassId { get; set; }
        [Required, MaxLength(30)] public string? Code { get; set; }
        [MaxLength(400)] public string? Description { get; set; }
    }

    public class UpdateClassCourseDto
    {
        [Required, Range(1, byte.MaxValue)] public byte? CourseId { get; set; }
        [Required, Range(1, byte.MaxValue)] public byte? ClassId { get; set; }
        [Required, MaxLength(30)] public string? Code { get; set; }
        [MaxLength(400)] public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

}
