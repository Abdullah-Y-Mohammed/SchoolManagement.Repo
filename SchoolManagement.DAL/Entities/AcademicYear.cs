using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class AcademicYear
{
    public int AcademicYearId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool IsActive { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual ICollection<AcademicTerm> AcademicTerms { get; set; } = new List<AcademicTerm>();

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<FeeStructure> FeeStructures { get; set; } = new List<FeeStructure>();
}
