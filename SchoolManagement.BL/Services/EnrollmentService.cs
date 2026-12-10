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
        Task<List<EnrollmentDocumentDto>> GetRequiredDocumentsAsync(int enrollmentId, CancellationToken ct = default);
        Task<List<EnrollmentDocumentDto>> GetUploadedDocumentsAsync(
        int enrollmentId,
        CancellationToken ct = default);
        Task<EnrollmentReadinessDto> GetReadinessAsync(int enrollmentId, CancellationToken ct = default);
        Task CompleteReadyEnrollmentsAsync(int studentId, CancellationToken ct = default);
    }

    public class EnrollmentService : IEnrollmentService
    {
        private readonly SchoolDbContext _context;
        private readonly ICurrentUser _currentUser;
        public EnrollmentService(SchoolDbContext context, ICurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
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
            await _context.SaveChangesAsync(ct);
            return await GetByIdAsync(enrollment.EnrollmentId, ct)?? throw AppException.BadRequest("Failed to create enrollment.");
        }

        public async Task<EnrollmentDto> GetByIdAsync(int enrollmentId, CancellationToken ct = default)
        { 
           return await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.EnrollmentId == enrollmentId)
                .Select(EnrollmentDto.Projection)
                .FirstOrDefaultAsync(ct)?? throw AppException.NotFound("Enrollment not found.");
        }
        public async Task<List<EnrollmentDocumentDto>> GetUploadedDocumentsAsync(
        int enrollmentId,
        CancellationToken ct = default)
        {
            var enrollment = await _context.Enrollments
                .AsNoTracking()
                .Where(e => e.EnrollmentId == enrollmentId)
                .Select(e => new
                {
                    e.StudentId,
                    StageId = e.Section.Class.StageId
                })
                .FirstOrDefaultAsync(ct);

            if (enrollment == null)
                throw AppException.NotFound("Enrollment not found.");

            return await (
                from r in _context.RegistrationDocumentRequirements
                where r.StageId == enrollment.StageId

                join d in _context.StudentDocuments
                    on new { enrollment.StudentId, r.DocumentTypeId }
                    equals new { d.StudentId, d.DocumentTypeId }

                orderby r.DocumentTypeId

                select new EnrollmentDocumentDto
                {
                    RequirementId = r.RequirementId,
                    DocumentTypeId = r.DocumentTypeId,
                    DocumentTypeName = r.DocumentType.Name,
                    IsRequired = r.IsRequired,
                    StudentDocumentId = d.StudentDocumentId,
                    Status = (enStudentDocumentStatus)d.Status,
                    SubmittedAt = d.SubmittedAt,
                    VerifiedAt = d.VerifiedAt,
                    HasFile = d.FilePath != null,
                    Notes = d.Notes
                }
            ).ToListAsync(ct);
        }
        public async Task<List<EnrollmentDocumentDto>> GetRequiredDocumentsAsync(
             int enrollmentId,
             CancellationToken ct)
        {
            if (!await _context.Enrollments
                .AnyAsync(e => e.EnrollmentId == enrollmentId, ct))
            {
                throw AppException.NotFound("Enrollment not found.");
            }

            var query =
                from e in _context.Enrollments
                where e.EnrollmentId == enrollmentId

                from r in _context.RegistrationDocumentRequirements
                    .Where(r => r.StageId == e.Section.Class.StageId
                             && r.IsRequired)

                join d in _context.StudentDocuments
                    on new { e.StudentId, r.DocumentTypeId }
                    equals new { d.StudentId, d.DocumentTypeId }
                    into studentDocs

                from d in studentDocs.DefaultIfEmpty()

                orderby r.DocumentTypeId

                select new EnrollmentDocumentDto
                {
                    RequirementId = r.RequirementId,
                    DocumentTypeId = r.DocumentTypeId,
                    DocumentTypeName = r.DocumentType.Name,
                    IsRequired = r.IsRequired,

                    StudentDocumentId = d != null
                        ? d.StudentDocumentId
                        : (int?)null,

                    Status = d != null
                        ? (enStudentDocumentStatus)d.Status
                        : enStudentDocumentStatus.NotSubmitted,

                    SubmittedAt = d != null ? d.SubmittedAt : null,
                    VerifiedAt = d != null ? d.VerifiedAt : null,

                    HasFile = d != null && d.FilePath != null,

                    Notes = d != null ? d.Notes : null
                };

            return await query.ToListAsync(ct);
        }
        private async Task<List<EnrollmentDocumentDto>> LoadDocumentsAsync(
            int enrollmentId,
            CancellationToken ct)
        {
            if (!await _context.Enrollments
                .AnyAsync(e => e.EnrollmentId == enrollmentId, ct))
            {
                throw AppException.NotFound("Enrollment not found.");
            }

            var query =
                from e in _context.Enrollments
                where e.EnrollmentId == enrollmentId

                from r in _context.RegistrationDocumentRequirements
                    .Where(r => r.StageId == e.Section.Class.StageId)

                join d in _context.StudentDocuments
                    on new { e.StudentId, r.DocumentTypeId }
                    equals new { d.StudentId, d.DocumentTypeId }
                    into studentDocs

                from d in studentDocs.DefaultIfEmpty()

                orderby r.DocumentTypeId

                select new EnrollmentDocumentDto
                {
                    RequirementId = r.RequirementId,
                    DocumentTypeId = r.DocumentTypeId,
                    DocumentTypeName = r.DocumentType.Name,
                    IsRequired = r.IsRequired,

                    StudentDocumentId = d != null
                        ? d.StudentDocumentId
                        : (int?)null,

                    Status = d != null
                        ? (enStudentDocumentStatus)d.Status
                        : enStudentDocumentStatus.NotSubmitted,

                    SubmittedAt = d != null ? d.SubmittedAt : null,
                    VerifiedAt = d != null ? d.VerifiedAt : null,

                    HasFile = d != null && d.FilePath != null,

                    Notes = d != null ? d.Notes : null
                };

            return await query.ToListAsync(ct);
        }

        public async Task<EnrollmentReadinessDto> GetReadinessAsync(int enrollmentId, CancellationToken ct = default)
        {
            var documents = await LoadDocumentsAsync(enrollmentId, ct);

            var missing = documents
                .Where(d => d.IsRequired && d.Status != enStudentDocumentStatus.Verified)
                .Select(d => d.DocumentTypeName)
                .ToList();

            return new EnrollmentReadinessDto
            {
                MissingDocuments = missing,
                CanActivate = missing.Count == 0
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
