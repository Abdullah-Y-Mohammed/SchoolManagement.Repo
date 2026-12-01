using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Period
{
    public int PeriodId { get; set; }

    public byte PeriodNumber { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual ICollection<WeeklySchedule> WeeklySchedules { get; set; } = new List<WeeklySchedule>();
}
