using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;


namespace SchoolManagement.BL.DTOs.Courses
{
    public class StudentCourseEnrollmentDTO
    {
        public int StudentCourseEnrollmentId { get; set; }

        public int CourseOfferingId { get; set; }

        public int EnrollmentId { get; set; }

        public byte Status { get; set; }

        public int? CreatedByUserId { get; set; }
        public Enrollment Enrollment { get; set; } = null!;
        public int StudentId { get; set; }
        public string ClassName { get; set; } = null!;

        public static Expression<Func<StudentCourseEnrollment, StudentCourseEnrollmentDTO>> Projection =>
            p => new StudentCourseEnrollmentDTO
            {
                StudentCourseEnrollmentId = p.StudentCourseEnrollmentId,
                CourseOfferingId = p.CourseOfferingId,
                EnrollmentId = p.EnrollmentId,
                Status = p.Status,
                CreatedByUserId = p.CreatedByUserId,
                StudentId = p.Enrollment.StudentId,
                ClassName = p.Enrollment.Section.Class.ClassName

            };
    }

    public class CreateStudentCourseEnrollmentDTO
    {
        public int CourseOfferingId { get; set; }

        public int EnrollmentId { get; set; }

        public byte Status { get; set; }
    }

    public class UpdateStudentCourseEnrollmentDTO
    {
        public int CourseOfferingId { get; set; }

        public int EnrollmentId { get; set; }

        public byte Status { get; set; }
    }
}
