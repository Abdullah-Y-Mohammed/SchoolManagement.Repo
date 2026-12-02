using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Course
{
    public byte CourseId { get; set; }

    public string Name { get; set; } = null!;

    public int? CreatedByUserId { get; set; }

    public virtual ICollection<ClassCourse> ClassCourses { get; set; } = new List<ClassCourse>();

    public virtual User? CreatedByUser { get; set; }
}
