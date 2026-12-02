using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class StudentExam
{
    public int StudentExamId { get; set; }

    public int StudentCourseEnrollmentId { get; set; }

    public int ExamId { get; set; }

    public byte AttemptNo { get; set; }

    public byte Status { get; set; }

    public decimal? Grade { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual Exam Exam { get; set; } = null!;

    public virtual StudentCourseEnrollment StudentCourseEnrollment { get; set; } = null!;
}
