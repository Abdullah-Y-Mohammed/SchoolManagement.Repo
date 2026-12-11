using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Fees;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.Services
{
    public interface IFeeService
    {
        Task<Fee> CreateForEnrollmentAsync(
            Enrollment enrollment,
            CancellationToken ct = default);
        Task<FeeDto> GetByEnrollmentIdAsync(
        int enrollmentId,
        CancellationToken ct = default);

        Task<List<FeeDto>> GetByStudentIdAsync(
            int studentId,
            CancellationToken ct = default);
    }


    public class FeeService : IFeeService
    {
        private readonly SchoolDbContext _context;

        public FeeService(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task<Fee> CreateForEnrollmentAsync(
            Enrollment enrollment,
            CancellationToken ct = default)
        {
            // 1. Get ClassId from Section
            var classId = await _context.Sections
                .Where(s => s.SectionId == enrollment.SectionId)
                .Select(s => (byte?)s.ClassId)
                .SingleOrDefaultAsync(ct);

            if (classId is null)
                throw AppException.NotFound("Section not found.");

            // 2. Find the applicable FeeStructure
            var feeStructure = await _context.FeeStructures
                .SingleOrDefaultAsync(fs =>
                    fs.ClassId == classId.Value &&
                    fs.AcademicYearId == enrollment.AcademicYearId,ct);

            if (feeStructure is null)
                throw AppException.NotFound(
                    "Fee structure not found for this class and academic year.");

            // 3. Validate installment configuration
            var installmentCount = (int)feeStructure.NumberOfInstallments;
            var totalAmount = feeStructure.TotalAmount;

            if (installmentCount <= 0 || totalAmount <= 0)
                throw AppException.Conflict(
                    "Invalid fee structure configuration.");

            // Convert to cents to avoid decimal division rounding issues.
            var totalCents = decimal.ToInt64(totalAmount * 100m);

            var baseCents = totalCents / installmentCount;
            var remainderCents = totalCents % installmentCount;

            if (baseCents <= 0)
                throw AppException.Conflict(
                    "The fee amount is too small for the number of installments.");

            // 4. Create Fee
            var fee = new Fee
            {
                Enrollment = enrollment,
                FeeStructureId = feeStructure.FeeStructureId,
                TotalAmount = totalAmount,
                Status = (byte)enFeeStatus.Active,
                CreatedByUserId = enrollment.CreatedByUserId
            };

            // 5. Create all installments
            var firstDueDate = DateOnly.FromDateTime(
                enrollment.RegistrationStartedAt);

            for (int i = 1; i <= installmentCount; i++)
            {
                var installmentCents = baseCents;

                // Put the rounding remainder in the last installment.
                if (i == installmentCount)
                    installmentCents += remainderCents;

                var installment = new Installment
                {
                    InstallmentNo = (byte)i,
                    Amount = installmentCents / 100m,
                    DueDate = firstDueDate.AddMonths(i - 1),
                    Status = (byte)enInstallmentStatus.Unpaid,
                    CreatedByUserId = enrollment.CreatedByUserId
                };

                fee.Installments.Add(installment);
            }

            // 6. Add to DbContext without saving.
            _context.Fees.Add(fee);

            return fee;
        }

        public async Task<FeeDto> GetByEnrollmentIdAsync(
            int enrollmentId,
            CancellationToken ct = default)
        {
            var fee = await _context.Fees
                .AsNoTracking()
                .Include(f => f.Installments)
                    .ThenInclude(i => i.Payments)
                .SingleOrDefaultAsync(
                    f => f.EnrollmentId == enrollmentId,
                    ct);

            if (fee is null)
                throw AppException.NotFound("Fee not found.");

            var dto = new FeeDto
            {
                FeeId = fee.FeeId,
                EnrollmentId = fee.EnrollmentId,
                FeeStructureId = fee.FeeStructureId,
                TotalAmount = fee.TotalAmount,
                CreatedAt = fee.CreatedAt,
                Status = (enFeeStatus)fee.Status,

                Installments = fee.Installments
                    .OrderBy(i => i.InstallmentNo)
                    .Select(i =>
                    {
                        var paidAmount = i.Payments.Sum(p => p.Amount);

                        return new InstallmentDto
                        {
                            InstallmentId = i.InstallmentId,
                            InstallmentNo = i.InstallmentNo,
                            Amount = i.Amount,
                            DueDate = i.DueDate,
                            Status = (enInstallmentStatus)i.Status,
                            PaidAmount = paidAmount,
                            RemainingAmount = i.Amount - paidAmount
                        };
                    })
                    .ToList()
            };

            dto.PaidAmount = dto.Installments.Sum(i => i.PaidAmount);
            dto.RemainingAmount = dto.TotalAmount - dto.PaidAmount;

            return dto;
        }

        public async Task<List<FeeDto>> GetByStudentIdAsync(
            int studentId,
            CancellationToken ct = default)
        {
            var enrollmentIds = await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Select(e => e.EnrollmentId)
                .ToListAsync(ct);

            var fees = new List<FeeDto>();

            foreach (var enrollmentId in enrollmentIds)
            {
                var fee = await GetByEnrollmentIdAsync(enrollmentId, ct);
                fees.Add(fee);
            }

            return fees;
        }
    }
}
