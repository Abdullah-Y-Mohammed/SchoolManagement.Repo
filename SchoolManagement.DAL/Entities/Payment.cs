using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int InstallmentId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidDate { get; set; }

    public byte PaymentMethod { get; set; }

    public string? Notes { get; set; }

    public int? CreatedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual Installment Installment { get; set; } = null!;
}
