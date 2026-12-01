using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class FeeStructure
{
    public int FeeStructureId { get; set; }

    public int AcademicYearId { get; set; }

    public decimal TotalAmount { get; set; }

    public byte NumberOfInstallments { get; set; }

    public byte ClassId { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual AcademicYear AcademicYear { get; set; } = null!;

    public virtual Class Class { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }

    public virtual ICollection<Fee> Fees { get; set; } = new List<Fee>();
}
