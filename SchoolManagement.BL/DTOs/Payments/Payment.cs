using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.DTOs.Payments
{
    public class PaymentCreateDto
    {
        public int InstallmentId { get; set; }
        public decimal Amount { get; set; }
        public byte PaymentMethod { get; set; }
        public string? Notes { get; set; }
    }

    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public int InstallmentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidDate { get; set; }
        public byte PaymentMethod { get; set; }
        public string? Notes { get; set; }
    }
}
