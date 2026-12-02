using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Exam
{
    public int ExamId { get; set; }

    public int CourseOfferingId { get; set; }

    public DateOnly ExamDate { get; set; }

    public TimeOnly? StartTime { get; set; }

    public TimeOnly? EndTime { get; set; }

    public decimal MaxGrade { get; set; }

    public decimal PassGrade { get; set; }

    public byte Status { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public byte ExamTypeId { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual CourseOffering CourseOffering { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual ExamType ExamType { get; set; } = null!;

    public virtual ICollection<StudentExam> StudentExams { get; set; } = new List<StudentExam>();
}
