using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class ClassCourse
{
    public int ClassCourseId { get; set; }

    public byte CourseId { get; set; }

    public byte ClassId { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<CourseOffering> CourseOfferings { get; set; } = new List<CourseOffering>();

    public virtual User? CreatedByUser { get; set; }
}
