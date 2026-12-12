using System.ComponentModel.DataAnnotations;


namespace SchoolManagement.BL.DTOs.Courses
{
    public class CourseOfferingDto
    {
        public int CourseOfferingId { get; set; }
        public int AcademicTermId { get; set; }
        public int? CreatedByUserId { get; set; }
        public int ClassCourseId { get; set; }
        public string ClassName { get; set; } = null!;
        public string CourseName { get; set; } = null!;
        public string TermName { get; set; } = null!;
        public byte TermOrder { get; set; }
    }

    public class CreateCourseOfferingDto
    {
        [Required, Range(1, int.MaxValue)] public int? AcademicTermId { get; set; }
        [Required, Range(1, int.MaxValue)] public int? ClassCourseId { get; set; }
    }
    public class UpdateCourseOfferingDto
    {
        [Required, Range(1, int.MaxValue)] public int? AcademicTermId { get; set; }
        [Required, Range(1, int.MaxValue)] public int? ClassCourseId { get; set; }
    }
}
