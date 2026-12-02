using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Fee
{
    public int FeeId { get; set; }

    public int EnrollmentId { get; set; }

    public int FeeStructureId { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public byte Status { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual Enrollment Enrollment { get; set; } = null!;

    public virtual FeeStructure FeeStructure { get; set; } = null!;

    public virtual ICollection<Installment> Installments { get; set; } = new List<Installment>();
}
