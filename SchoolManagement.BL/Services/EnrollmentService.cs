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
        Task<List<EnrollmentDto>> GetAllEnrollments(CancellationToken ct = default);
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

        public async Task<List<EnrollmentDto>> GetAllEnrollments(CancellationToken ct = default)
        {
            return await _context.Enrollments.Select(EnrollmentDto.Projection)
                .ToListAsync(ct);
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
                .Select(e => new { e.StudentId, e.Section.Class.StageId })
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Enrollment not found.");

            // متطلبات المرحلة حسب نوع المستند
            var requirements = await _context.RegistrationDocumentRequirements
                .Where(r => r.StageId == enrollment.StageId)
                .Select(r => new
                {
                    r.RequirementId,
                    r.DocumentTypeId,
                    r.DocumentType.Name,
                    r.IsRequired
                })
                .ToDictionaryAsync(r => r.DocumentTypeId, ct);

            // مستندات الطالب
            var docs = await _context.StudentDocuments
                .Where(d => d.StudentId == enrollment.StudentId)
                .Where(d => !uploadedOnly || d.FilePath != null)
                .OrderByDescending(d => d.SubmittedAt)
                .Select(d => new EnrollmentDocumentDto
                {
                    StudentDocumentId = d.StudentDocumentId,
                    DocumentTypeId = d.DocumentTypeId,
                    DocumentTypeName = d.DocumentType.Name,
                    Status = (enStudentDocumentStatus)d.Status,
                    SubmittedAt = d.SubmittedAt,
                    VerifiedAt = d.VerifiedAt,
                    HasFile = d.FilePath != null,
                    Notes = d.Notes
                })
                .ToListAsync(ct);

            // ربط كل مستند بمتطلبه إن وُجد
            foreach (var d in docs)
            {
                if (requirements.TryGetValue(d.DocumentTypeId, out var r))
                {
                    d.RequirementId = r.RequirementId;
                    d.IsRequired = r.IsRequired;
                }
            }

            IEnumerable<EnrollmentDocumentDto> result = docs;

            // إضافة المتطلبات التي لم تُرفع
            if (!uploadedOnly)
            {
                var submittedTypes = docs.Select(d => d.DocumentTypeId).ToHashSet();

                result = result.Concat(requirements.Values
                    .Where(r => !submittedTypes.Contains(r.DocumentTypeId))
                    .Select(r => new EnrollmentDocumentDto
                    {
                        RequirementId = r.RequirementId,
                        DocumentTypeId = r.DocumentTypeId,
                        DocumentTypeName = r.Name,
                        IsRequired = r.IsRequired,
                        Status = enStudentDocumentStatus.NotSubmitted
                    }));
            }

            return result
                .Where(x => !requiredOnly || x.IsRequired)
                .OrderBy(x => x.DocumentTypeId)
                .ToList();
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
