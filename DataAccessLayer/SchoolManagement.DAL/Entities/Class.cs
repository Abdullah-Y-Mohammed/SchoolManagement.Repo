using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Class
{
    public byte ClassId { get; set; }

    public byte StageId { get; set; }

    public string ClassName { get; set; } = null!;

    public int? CreatedByUserId { get; set; }

    public int? HomeroomTeacherId { get; set; }

    public virtual ICollection<ClassCourse> ClassCourses { get; set; } = new List<ClassCourse>();

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();

    public virtual Teacher? HomeroomTeacher { get; set; }

    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();

    public virtual Stage Stage { get; set; } = null!;
}
