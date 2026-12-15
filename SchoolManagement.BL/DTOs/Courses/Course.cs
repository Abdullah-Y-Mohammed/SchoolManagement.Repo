using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;



namespace SchoolManagement.BL.DTOs.Courses
{
    public class CourseDto
    {
        public byte CourseId { get; set; }
        public string? Name { get; set; }
        public string? CreatedByUsername { get; set; }

    }

    public class CreateCourseDto
    {
        [Required, MaxLength(50)] 
        public string? Name { get; set; }

    }
    public class UpdateCourseDto
    {
        public string Name { get; set; } = null!;
    }
}
