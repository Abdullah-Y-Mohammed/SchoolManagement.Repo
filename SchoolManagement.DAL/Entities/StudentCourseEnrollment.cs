using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class StudentCourseEnrollment
{
    public int StudentCourseEnrollmentId { get; set; }

    public int CourseOfferingId { get; set; }

    public int EnrollmentId { get; set; }

    public byte Status { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual CourseOffering CourseOffering { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual Enrollment Enrollment { get; set; } = null!;

    public virtual StudentCourseResult? StudentCourseResult { get; set; }

    public virtual ICollection<StudentExam> StudentExams { get; set; } = new List<StudentExam>();
}
