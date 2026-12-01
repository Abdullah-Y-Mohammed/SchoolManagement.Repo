using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class StudentCourseResult
{
    public int StudentCourseResultId { get; set; }

    public int StudentCourseEnrollmentId { get; set; }

    public decimal FinalGrade { get; set; }

    public decimal MaxGrade { get; set; }

    public decimal PassGrade { get; set; }

    public byte Status { get; set; }

    public bool IsApproved { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? CreatedByUserId { get; set; }

    public int? ApprovedByUserId { get; set; }

    public virtual User? ApprovedByUser { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual StudentCourseEnrollment StudentCourseEnrollment { get; set; } = null!;
}
