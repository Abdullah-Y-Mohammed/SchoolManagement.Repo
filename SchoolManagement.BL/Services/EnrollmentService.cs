using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Enrollments;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace SchoolManagement.BL.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> CreateAsync(EnrollmentCreateDto dto, CancellationToken ct = default);
        Task<EnrollmentDto> GetByIdAsync(int enrollmentId, CancellationToken ct = default);
        Task<List<EnrollmentDocumentDto>> GetDocumentsAsync(int enrollmentId, CancellationToken ct = default);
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
                throw new KeyNotFoundException("Student not found.");

            if (!await _context.AcademicYears.AnyAsync(y => y.AcademicYearId == yearId, ct))
                throw new KeyNotFoundException("Academic year not found.");

            if (!await _context.Sections.AnyAsync(s => s.SectionId == sectionId, ct))
                throw new KeyNotFoundException("Section not found.");

            var alreadyEnrolled = await _context.Enrollments.AnyAsync(e =>
                e.StudentId == studentId &&
                e.AcademicYearId == yearId &&
                e.Status != (byte)enEnrollmentStatus.Cancelled, ct);

            if (alreadyEnrolled)
                throw new InvalidOperationException("Student is already enrolled in this academic year.");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                AcademicYearId = yearId,
                SectionId = sectionId,
                Status = (byte)enEnrollmentStatus.Pending,
                RegistrationStartedAt = DateTime.Now,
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
                .FirstOrDefaultAsync(ct)?? throw new KeyNotFoundException("Enrollment not found.");
        }

        public Task<List<EnrollmentDocumentDto>> GetDocumentsAsync(int enrollmentId, CancellationToken ct = default) =>
            LoadDocumentsAsync(enrollmentId, ct);

        // المتطلبات تأتي من RegistrationDocumentRequirements حسب مرحلة الصف，
        // والمستندات من StudentDocuments حسب الطالب
        private async Task<List<EnrollmentDocumentDto>> LoadDocumentsAsync(int enrollmentId, CancellationToken ct)
        {
            // فحص خفيف حتى نفرّق بين "التسجيل غير موجود" و"لا توجد متطلبات"
            if (!await _context.Enrollments.AnyAsync(e => e.EnrollmentId == enrollmentId, ct))
                throw AppException.NotFound("Enrollment not found.");

            var query = _context.Enrollments
                .Where(e => e.EnrollmentId == enrollmentId)
                .SelectMany(e => _context.RegistrationDocumentRequirements
                    .Where(r => r.StageId == e.Section.Class.StageId)
                    .Select(r => new
                    {
                        Requirement = r,
                        Doc = _context.StudentDocuments
                            .Where(d => d.StudentId == e.StudentId && d.DocumentTypeId == r.DocumentTypeId)
                            .OrderByDescending(d => d.StudentDocumentId)
                            .FirstOrDefault()
                    }))
                .OrderBy(x => x.Requirement.DocumentTypeId)
                .Select(x => new EnrollmentDocumentDto
                {
                    RequirementId = x.Requirement.RequirementId,
                    DocumentTypeId = x.Requirement.DocumentTypeId,
                    DocumentTypeName = x.Requirement.DocumentType.Name,
                    IsRequired = x.Requirement.IsRequired,
                    StudentDocumentId = x.Doc != null ? x.Doc.StudentDocumentId : (int?)null,
                    Status = x.Doc != null
                        ? (enStudentDocumentStatus)x.Doc.Status
                        : enStudentDocumentStatus.NotSubmitted,
                    SubmittedAt = x.Doc != null ? x.Doc.SubmittedAt : null,
                    VerifiedAt = x.Doc != null ? x.Doc.VerifiedAt : null,
                    HasFile = x.Doc != null && x.Doc.FilePath != null,
                    Notes = x.Doc != null ? x.Doc.Notes : null
                });

            Console.WriteLine(query.ToQueryString());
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
                enrollment.RegistrationCompletedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync(ct);
        }
    }
}
