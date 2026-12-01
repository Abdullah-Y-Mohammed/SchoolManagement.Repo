using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class CourseOffering
{
    public int CourseOfferingId { get; set; }

    public int AcademicTermId { get; set; }

    public int? CreatedByUserId { get; set; }

    public int ClassCourseId { get; set; }

    public virtual AcademicTerm AcademicTerm { get; set; } = null!;

    public virtual ClassCourse ClassCourse { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

    public virtual ICollection<StudentCourseEnrollment> StudentCourseEnrollments { get; set; } = new List<StudentCourseEnrollment>();

    public virtual ICollection<TeacherCourseAssignment> TeacherCourseAssignments { get; set; } = new List<TeacherCourseAssignment>();
}
