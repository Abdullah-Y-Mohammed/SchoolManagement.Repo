using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Enrollment
{
    public int EnrollmentId { get; set; }

    public int StudentId { get; set; }

    public int AcademicYearId { get; set; }

    public DateTime RegistrationStartedAt { get; set; }

    public DateTime? RegistrationCompletedAt { get; set; }

    public byte Status { get; set; }

    public byte SectionId { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual AcademicYear AcademicYear { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual Fee? Fee { get; set; }

    public virtual Section Section { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual ICollection<StudentCourseEnrollment> StudentCourseEnrollments { get; set; } = new List<StudentCourseEnrollment>();
}
