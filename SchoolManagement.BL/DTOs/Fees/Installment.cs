using SchoolManagement.BL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.DTOs.Fees
{
    public class InstallmentDto
    {
        public int InstallmentId { get; set; }
        public byte InstallmentNo { get; set; }
        public decimal Amount { get; set; }
        public DateOnly DueDate { get; set; }
        public enInstallmentStatus Status { get; set; }

        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}
