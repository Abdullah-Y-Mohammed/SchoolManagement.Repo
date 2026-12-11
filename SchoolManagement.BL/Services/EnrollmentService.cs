using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Enrollments;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;


namespace SchoolManagement.BL.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> CreateAsync(EnrollmentCreateDto dto, CancellationToken ct = default);
        Task<EnrollmentDto> GetByIdAsync(int enrollmentId, CancellationToken ct = default);
        Task<List<EnrollmentDocumentDto>> GetDocumentChecklistAsync(int enrollmentId, CancellationToken ct = default);
        Task<List<EnrollmentDocumentDto>> GetRequiredDocumentsAsync(int enrollmentId, CancellationToken ct = default);
        Task<List<EnrollmentDocumentDto>> GetUploadedDocumentsAsync(int enrollmentId, CancellationToken ct = default);
        Task<EnrollmentReadinessDto> GetReadinessAsync(int enrollmentId, CancellationToken ct = default);
        Task CompleteReadyEnrollmentsAsync(int studentId, CancellationToken ct = default);
    }

    public class EnrollmentService : IEnrollmentService
    {
        private readonly SchoolDbContext _context;
        private readonly ICurrentUser _currentUser;
        private readonly IFeeService _feeService;
        public EnrollmentService(SchoolDbContext context, ICurrentUser currentUser, IFeeService feeService)
        {
            _context = context;
            _currentUser = currentUser;
            _feeService = feeService;
        }
        public async Task<EnrollmentDto> CreateAsync(EnrollmentCreateDto dto, CancellationToken ct = default)
        {
            var studentId = dto.StudentId!.Value;
            var yearId = dto.AcademicYearId!.Value;
            var sectionId = dto.SectionId!.Value;

            if (!await _context.Students.AnyAsync(s => s.StudentId == studentId, ct))
                throw AppException.NotFound("Student not found.");

            if (!await _context.AcademicYears.AnyAsync(y => y.AcademicYearId == yearId, ct))
                throw AppException.NotFound("Academic year not found.");

            if (!await _context.Sections.AnyAsync(s => s.SectionId == sectionId, ct))
                throw AppException.NotFound("Section not found.");

            var alreadyEnrolled = await _context.Enrollments.AnyAsync(e =>
                e.StudentId == studentId &&
                e.AcademicYearId == yearId &&
                e.Status != (byte)enEnrollmentStatus.Cancelled, ct);

            if (alreadyEnrolled)
                throw AppException.Conflict("Student is already enrolled in this academic year.");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                AcademicYearId = yearId,
                SectionId = sectionId,
                Status = (byte)enEnrollmentStatus.Pending,
                RegistrationStartedAt = DateTime.UtcNow,
                CreatedByUserId = _currentUser.UserId
            };

            _context.Enrollments.Add(enrollment);
            await _feeService.CreateForEnrollmentAsync(enrollment, ct);
            await _context.SaveChangesAsync(ct);
            return await GetByIdAsync(enrollment.EnrollmentId, ct);
        }

        public async Task<EnrollmentDto> GetByIdAsync(int enrollmentId, CancellationToken ct = default)
        { 
           return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.EnrollmentId == enrollmentId)
                .Select(EnrollmentDto.Projection)
                .FirstOrDefaultAsync(ct)?? throw AppException.NotFound("Enrollment not found.");
        }
        public Task<List<EnrollmentDocumentDto>> GetDocumentChecklistAsync(
        int enrollmentId, CancellationToken ct = default) =>
        LoadDocumentsAsync(enrollmentId, requiredOnly: false, uploadedOnly: false, ct);
        public Task<List<EnrollmentDocumentDto>> GetRequiredDocumentsAsync(
        int enrollmentId, CancellationToken ct = default) =>
        LoadDocumentsAsync(enrollmentId, requiredOnly: true, uploadedOnly: false, ct);

        public Task<List<EnrollmentDocumentDto>> GetUploadedDocumentsAsync(
            int enrollmentId, CancellationToken ct = default) =>
            LoadDocumentsAsync(enrollmentId, requiredOnly: false, uploadedOnly: true, ct);

        private async Task<List<EnrollmentDocumentDto>> LoadDocumentsAsync(
    int enrollmentId, bool requiredOnly, bool uploadedOnly, CancellationToken ct)
        {
            var enrollment = await _context.Enrollments
                .Where(e => e.EnrollmentId == enrollmentId)
                .Select(e => new { e.StudentId, StageId = e.Section.Class.StageId })
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Enrollment not found.");

            // 1) متطلبات المرحلة
            var requirements = await _context.RegistrationDocumentRequirements
                .AsNoTracking()
                .Where(r => r.StageId == enrollment.StageId)
                .Select(r => new
                {
                    r.RequirementId,
                    r.DocumentTypeId,
                    DocumentTypeName = r.DocumentType.Name,
                    r.IsRequired
                })
                .ToListAsync(ct);

            // 2) كل مستندات الطالب (مطلوبة أو لا)
            var docs = await _context.StudentDocuments
                .AsNoTracking()
                .Where(d => d.StudentId == enrollment.StudentId)
                .Select(d => new
                {
                    d.StudentDocumentId,
                    d.DocumentTypeId,
                    DocumentTypeName = d.DocumentType.Name,
                    d.Status,
                    d.SubmittedAt,
                    d.VerifiedAt,
                    HasFile = d.FilePath != null,
                    d.Notes
                })
                .ToListAsync(ct);

            var docsByType = docs.ToLookup(d => d.DocumentTypeId);
            var result = new List<EnrollmentDocumentDto>();

            // أ) المتطلبات (مع مستنداتها إن وُجدت)
            foreach (var r in requirements)
            {
                if (requiredOnly && !r.IsRequired) continue;

                var matched = docsByType[r.DocumentTypeId].ToList();

                if (matched.Count == 0)
                {
                    if (uploadedOnly) continue;

                    result.Add(new EnrollmentDocumentDto
                    {
                        RequirementId = r.RequirementId,
                        DocumentTypeId = r.DocumentTypeId,
                        DocumentTypeName = r.DocumentTypeName,
                        IsRequired = r.IsRequired,
                        StudentDocumentId = null,
                        Status = enStudentDocumentStatus.NotSubmitted,
                        HasFile = false
                    });
                    continue;
                }

                foreach (var d in matched)
                {
                    result.Add(new EnrollmentDocumentDto
                    {
                        RequirementId = r.RequirementId,
                        DocumentTypeId = r.DocumentTypeId,
                        DocumentTypeName = r.DocumentTypeName,
                        IsRequired = r.IsRequired,
                        StudentDocumentId = d.StudentDocumentId,
                        Status = (enStudentDocumentStatus)d.Status,
                        SubmittedAt = d.SubmittedAt,
                        VerifiedAt = d.VerifiedAt,
                        HasFile = d.HasFile,
                        Notes = d.Notes
                    });
                }
            }

            // ب) مستندات مرفوعة ليس لها متطلب في هذه المرحلة
            if (!requiredOnly)
            {
                var requirementTypeIds = requirements.Select(r => r.DocumentTypeId).ToHashSet();

                foreach (var d in docs.Where(d => !requirementTypeIds.Contains(d.DocumentTypeId)))
                {
                    result.Add(new EnrollmentDocumentDto
                    {
                        RequirementId = null,               // لا يوجد متطلب
                        DocumentTypeId = d.DocumentTypeId,
                        DocumentTypeName = d.DocumentTypeName,
                        IsRequired = false,
                        StudentDocumentId = d.StudentDocumentId,
                        Status = (enStudentDocumentStatus)d.Status,
                        SubmittedAt = d.SubmittedAt,
                        VerifiedAt = d.VerifiedAt,
                        HasFile = d.HasFile,
                        Notes = d.Notes
                    });
                }
            }

            return result.OrderBy(x => x.DocumentTypeId).ToList();
        }

        public async Task<EnrollmentReadinessDto> GetReadinessAsync(int enrollmentId, CancellationToken ct = default)
        {
            var documents = await GetRequiredDocumentsAsync(enrollmentId, ct);

            var missing = documents
                .Where(d => d.Status != enStudentDocumentStatus.Verified)
                .Select(d => d.DocumentTypeName)
                .ToList();
            var firstInstallmentPaid = await _context.Installments.AnyAsync(i =>
                i.Fee.EnrollmentId == enrollmentId &&
                i.InstallmentNo == 1 &&
                i.Status == (byte)enInstallmentStatus.Paid, ct);
            return new EnrollmentReadinessDto
            {
                MissingDocuments = missing,
                CanActivate = missing.Count == 0 && firstInstallmentPaid                
            };
        }

        public async Task CompleteReadyEnrollmentsAsync(int studentId, CancellationToken ct = default)
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.StudentId == studentId && e.Status == (byte)enEnrollmentStatus.Pending)
                .ToListAsync(ct);

            foreach (var enrollment in enrollments)
            {
                var readiness = await GetReadinessAsync(enrollment.EnrollmentId, ct);
                if (!readiness.CanActivate) continue;

                enrollment.Status = (byte)enEnrollmentStatus.Completed;
                enrollment.RegistrationCompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(ct);
        }
    }
}
