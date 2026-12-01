using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class TeacherCourseAssignment
{
    public int TeacherCourseAssignmentId { get; set; }

    public int TeacherId { get; set; }

    public int CourseOfferingId { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual CourseOffering CourseOffering { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual Teacher Teacher { get; set; } = null!;

    public virtual ICollection<WeeklySchedule> WeeklySchedules { get; set; } = new List<WeeklySchedule>();
}
