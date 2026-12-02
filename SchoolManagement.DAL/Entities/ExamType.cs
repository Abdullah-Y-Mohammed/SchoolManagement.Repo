using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class ExamType
{
    public byte ExamTypeId { get; set; }

    public string Name { get; set; } = null!;

    public decimal MaxGrade { get; set; }

    public decimal PassGrade { get; set; }

    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
