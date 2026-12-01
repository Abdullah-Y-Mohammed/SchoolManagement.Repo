using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Section
{
    public byte SectionId { get; set; }

    public byte ClassId { get; set; }

    public string SectionName { get; set; } = null!;

    public int? CreatedByUserId { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<WeeklySchedule> WeeklySchedules { get; set; } = new List<WeeklySchedule>();
}
