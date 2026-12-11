using System.Data;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Payments;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Entities;
using SchoolManagement.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.BL.Services
{
    public interface IPaymentService
    {
        Task<PaymentDto> CreateAsync(
            PaymentCreateDto dto,
            CancellationToken ct = default);

        Task<List<PaymentDto>> GetByInstallmentIdAsync(
            int installmentId,
            CancellationToken ct = default);
    }

    public class PaymentService : IPaymentService
    {
        private readonly SchoolDbContext _context;
        private readonly IEnrollmentService _enrollmentService;
        private readonly ICurrentUser _currentUser;

        public PaymentService(
            SchoolDbContext context,
            IEnrollmentService enrollmentService,
            ICurrentUser currentUser)
        {
            _context = context;
            _enrollmentService = enrollmentService;
            _currentUser = currentUser;
        }

        public async Task<PaymentDto> CreateAsync(
            PaymentCreateDto dto,
            CancellationToken ct = default)
        {
            // 1. التحقق من المدخلات (400)
            if (dto.Amount <= 0)
                throw AppException.BadRequest("Payment amount must be greater than zero.");

            if (decimal.Round(dto.Amount, 2) != dto.Amount)
                throw AppException.BadRequest("Payment amount cannot have more than two decimal places.");

            if (dto.Notes?.Length > 255)
                throw AppException.BadRequest("Notes cannot exceed 255 characters.");

            // 2. معاملة متسلسلة
            await using var transaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            // 3. تحميل القسط مع الدفعات والرسوم والتسجيل
            var installment = await _context.Installments
                .Include(i => i.Payments)
                .Include(i => i.Fee)
                    .ThenInclude(f => f.Enrollment)
                .SingleOrDefaultAsync(i => i.InstallmentId == dto.InstallmentId, ct)
                ?? throw AppException.NotFound("Installment not found.");

            if (installment.Fee.Status != (byte)enFeeStatus.Active)
                throw AppException.Conflict("This fee is not active.");

            if (installment.Fee.Enrollment.Status == (byte)enEnrollmentStatus.Cancelled)
                throw AppException.Conflict("Cannot pay for a cancelled enrollment.");

            // 4. المتبقي
            var paidAmount = installment.Payments.Sum(p => p.Amount);
            var remainingAmount = installment.Amount - paidAmount;

            if (remainingAmount <= 0)
                throw AppException.Conflict("This installment is already fully paid.");

            if (dto.Amount > remainingAmount)
                throw AppException.Conflict(
                    $"Payment exceeds the remaining amount ({remainingAmount:N2}).");

            // 5. إنشاء الدفعة
            var payment = new Payment
            {
                InstallmentId = installment.InstallmentId,
                Amount = dto.Amount,
                PaidDate = DateTime.UtcNow,
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes,
                CreatedByUserId = _currentUser.UserId
            };
            _context.Payments.Add(payment);

            // 6. حالة القسط
            var newPaidAmount = paidAmount + dto.Amount;
            installment.Status = newPaidAmount == installment.Amount
                ? (byte)enInstallmentStatus.Paid
                : (byte)enInstallmentStatus.PartiallyPaid;

            await _context.SaveChangesAsync(ct);

            // 7. إعادة فحص جاهزية التسجيل
            await _enrollmentService.CompleteReadyEnrollmentsAsync(
                installment.Fee.Enrollment.StudentId, ct);

            // 8. تأكيد المعاملة
            await transaction.CommitAsync(ct);

            return new PaymentDto
            {
                PaymentId = payment.PaymentId,
                InstallmentId = payment.InstallmentId,
                Amount = payment.Amount,
                PaidDate = payment.PaidDate,
                PaymentMethod = payment.PaymentMethod,
                Notes = payment.Notes
            };
        }

        public async Task<List<PaymentDto>> GetByInstallmentIdAsync(
            int installmentId,
            CancellationToken ct = default)
        {
            if (!await _context.Installments.AnyAsync(
                    i => i.InstallmentId == installmentId, ct))
            {
                throw AppException.NotFound("Installment not found.");
            }

            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.InstallmentId == installmentId)
                .OrderBy(p => p.PaidDate)
                .Select(p => new PaymentDto
                {
                    PaymentId = p.PaymentId,
                    InstallmentId = p.InstallmentId,
                    Amount = p.Amount,
                    PaidDate = p.PaidDate,
                    PaymentMethod = p.PaymentMethod,
                    Notes = p.Notes
                })
                .ToListAsync(ct);
        }
    }
}
