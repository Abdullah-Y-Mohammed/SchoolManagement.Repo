using SchoolManagement.BL.Enums;


namespace SchoolManagement.BL.DTOs.Fees
{
    public class FeeDto
    {
        public int FeeId { get; set; }
        public int EnrollmentId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public enFeeStatus Status { get; set; }

        public List<InstallmentDto> Installments { get; set; } = new();
    }
}
