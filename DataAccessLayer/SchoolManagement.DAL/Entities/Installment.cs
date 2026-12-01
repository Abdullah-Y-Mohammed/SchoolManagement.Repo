using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Installment
{
    public int InstallmentId { get; set; }

    public int FeeId { get; set; }

    public byte InstallmentNo { get; set; }

    public decimal Amount { get; set; }

    public DateOnly DueDate { get; set; }

    public byte Status { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual Fee Fee { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
