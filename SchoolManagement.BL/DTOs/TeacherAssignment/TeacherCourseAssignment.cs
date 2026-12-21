using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using SchoolManagement.DAL.Entities;


namespace SchoolManagement.BL.DTOs.TeacherAssignment
{
    public class TeacherCourseAssignmentDTO
    {
        public int TeacherCourseAssignmentId { get; set; }

        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = null!;

        public int CourseOfferingId { get; set; }

        public int? CreatedByUserId { get; set; }

        public static Expression<Func<TeacherCourseAssignment, TeacherCourseAssignmentDTO>> projection =>
            p => new TeacherCourseAssignmentDTO
            {
                TeacherCourseAssignmentId = p.TeacherCourseAssignmentId,
                TeacherId = p.TeacherId,
                TeacherName = p.Teacher.FirstName + " " + p.Teacher.LastName,
                CourseOfferingId = p.CourseOfferingId,
                CreatedByUserId = p.CreatedByUserId
            };
    }

    public class CreateTeacherCourseAssignmentDTO
    {
        public int? TeacherId { get; set; }
        public int? CourseOfferingId { get; set; }
    }

    public class UpdateTeacherCourseAssignmentDTO
    {
        public int TeacherId { get; set; }
        public int CourseOfferingId { get; set; }
    }
}
