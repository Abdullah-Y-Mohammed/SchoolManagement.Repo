using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class AcademicTerm
{
    public int AcademicTermId { get; set; }

    public int AcademicYearId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public byte TermOrder { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual AcademicYear AcademicYear { get; set; } = null!;

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual User? CreatedByUser { get; set; }
    public virtual ICollection<WeeklySchedule> WeeklySchedules { get; set; }
    = new List<WeeklySchedule>();
}
