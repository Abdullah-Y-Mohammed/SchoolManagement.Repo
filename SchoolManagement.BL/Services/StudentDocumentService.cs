using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.EnrollmentDocuments;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System.IO;


namespace SchoolManagement.BL.Services
{
    public class DocumentStorageOptions
    {
        public string RootPath { get; set; } = null!;
    }

    public record StudentDocumentFile(Stream Content, string ContentType, string DownloadName);

    public interface IStudentDocumentService
    {
        Task<List<StudentDocumentDto>> GetAllByStudentIdAsync(int studentId, CancellationToken ct = default);
        Task<StudentDocumentDto> GetByIdAsync(int studentId, int documentId, CancellationToken ct = default);
        Task<StudentDocumentDto> UploadAsync(int studentId, StudentDocumentUploadDto dto, CancellationToken ct = default);
        Task<StudentDocumentDto> ReviewAsync(int studentId,int documentId,StudentDocumentReviewDto dto,CancellationToken ct = default);
        Task<StudentDocumentFile> GetFileAsync(int studentId, int documentId, CancellationToken ct = default);
    }

    public class StudentDocumentService : IStudentDocumentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private sealed record AllowedFileType(byte[] Signature, string ContentType);

        private static readonly Dictionary<string, AllowedFileType> AllowedTypes = new()
        {
            [".pdf"] = new(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }, "application/pdf"),
            [".png"] = new(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }, "image/png"),
            [".jpg"] = new(new byte[] { 0xFF, 0xD8, 0xFF }, "image/jpeg"),
            [".jpeg"] = new(new byte[] { 0xFF, 0xD8, 0xFF }, "image/jpeg")
        };

        private static readonly int MaxSignatureLength = AllowedTypes.Values.Max(t => t.Signature.Length);

        private readonly IEnrollmentService _enrollmentService;
        private readonly SchoolDbContext _context;
        private readonly DocumentStorageOptions _options;
        private readonly ICurrentUser _currentUser;

        public StudentDocumentService(SchoolDbContext context, DocumentStorageOptions options,ICurrentUser currentuser,IEnrollmentService enrollmentService)
        {
            _context = context;
            _options = options;
            _currentUser = currentuser;
            _enrollmentService = enrollmentService;
        }

        public async Task<List<StudentDocumentDto>> GetAllByStudentIdAsync(int studentId, CancellationToken ct = default)
        {
            await EnsureStudentExistsAsync(studentId, ct);

            return await _context.StudentDocuments
                .Where(d => d.StudentId == studentId)
                .OrderBy(d => d.DocumentTypeId)
                .Select(StudentDocumentDto.Projection)
                .ToListAsync(ct);
        }

        public async Task<StudentDocumentDto> GetByIdAsync(int studentId, int documentId, CancellationToken ct = default)
        {
            return await _context.StudentDocuments
                .Where(d => d.StudentId == studentId && d.StudentDocumentId == documentId)
                .Select(StudentDocumentDto.Projection)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Document not found.");
        }
        public async Task<StudentDocumentDto> UploadAsync(int studentId, StudentDocumentUploadDto dto, CancellationToken ct = default)
        {
            await EnsureStudentExistsAsync(studentId, ct);

            if (!await _context.DocumentTypes.AnyAsync(t => t.DocumentTypeId == dto.DocumentTypeId, ct))
                throw AppException.NotFound("Document type not found.");

            var hasEnrollment = await _context.Enrollments.AnyAsync(e =>
            e.StudentId == studentId && e.Status != (byte)enEnrollmentStatus.Cancelled, ct);
            if (!hasEnrollment)
                throw AppException.Conflict("The student has no active enrollment.");

            var document = await _context.StudentDocuments.FirstOrDefaultAsync(
                d => d.StudentId == studentId && d.DocumentTypeId == dto.DocumentTypeId, ct);

            if (document?.Status == (byte)enStudentDocumentStatus.Verified)
                throw AppException.Conflict("An accepted document cannot be replaced.");

            var oldFile = document?.FilePath;
            var newFile = await SaveFileAsync(dto, ct);

            try
            {
                if (document is null)
                {
                    document = new StudentDocument
                    {
                        StudentId = studentId,
                        DocumentTypeId = dto.DocumentTypeId,
                        CreatedByUserId = _currentUser.UserId
                    };
                    _context.StudentDocuments.Add(document);
                }

                document.FilePath = newFile;
                document.Status = (byte)enStudentDocumentStatus.Pending;
                document.SubmittedAt = DateTime.UtcNow;
                document.VerifiedAt = null;
                document.VerifiedByUserId = null;
                document.Notes = Clean(dto.Notes);

                await _context.SaveChangesAsync(ct);
            }
            catch
            {
                DeleteFile(newFile); // لا نترك ملفاً بدون سجل
                throw;
            }

            DeleteFile(oldFile);
            return await GetByIdAsync(studentId, document.StudentDocumentId, ct);
        }

        public async Task<StudentDocumentDto> ReviewAsync(int studentId, int documentId, StudentDocumentReviewDto dto,CancellationToken ct = default)
        {
            if (dto.Status is not (enStudentDocumentStatus.Verified or enStudentDocumentStatus.Rejected))
                throw AppException.BadRequest("The status must be either verified or rejected.");

            if (dto.Status == enStudentDocumentStatus.Rejected && string.IsNullOrWhiteSpace(dto.Notes))
                throw AppException.BadRequest("The reason for rejection is required.");

            var document = await _context.StudentDocuments.FirstOrDefaultAsync(
                    d => d.StudentId == studentId && d.StudentDocumentId == documentId, ct)
                ?? throw AppException.NotFound("Document not found.");

            if (document.Status != (byte)enStudentDocumentStatus.Pending)
                throw AppException.Conflict("The document is not pending review.");

            document.Status = (byte)dto.Status.Value;
            document.Notes = Clean(dto.Notes);
            document.VerifiedAt = DateTime.UtcNow;
            document.VerifiedByUserId = _currentUser.UserId;

            await _context.SaveChangesAsync(ct);
            if (dto.Status == enStudentDocumentStatus.Verified)
            {
                await _enrollmentService.CompleteReadyEnrollmentsAsync(document.StudentId, ct);
            }
            return await GetByIdAsync(studentId, document.StudentDocumentId, ct);   
        }

        public async Task<StudentDocumentFile> GetFileAsync(int studentId, int documentId,
            CancellationToken ct = default)
        {
            var storedName = await _context.StudentDocuments
                .Where(d => d.StudentId == studentId && d.StudentDocumentId == documentId)
                .Select(d => d.FilePath)
                .FirstOrDefaultAsync(ct);

            if (storedName is null) throw AppException.NotFound("Document not found.");

            var path = GetFullPath(storedName);
            if (!File.Exists(path)) throw AppException.NotFound("File not found.");

            var ext = Path.GetExtension(storedName).ToLowerInvariant();
            if (!AllowedTypes.TryGetValue(ext, out var type))
                throw AppException.NotFound("File not found.");

            // ...
            return new StudentDocumentFile(File.OpenRead(path), type.ContentType, $"document-{documentId}{ext}");
        }

        private async Task EnsureStudentExistsAsync(int studentId, CancellationToken ct)
        {
            if (!await _context.Students.AnyAsync(s => s.StudentId == studentId, ct))
                throw AppException.NotFound("Student not found.");
        }

        private async Task<string> SaveFileAsync(StudentDocumentUploadDto dto, CancellationToken ct)
        {
            if (dto.Length <= 0 || dto.Length > MaxFileSize)
                throw AppException.BadRequest("File size is not acceptable (maximum 5MB).");

            var ext = Path.GetExtension(dto.FileName).ToLowerInvariant();
            if (!AllowedTypes.TryGetValue(ext, out var type))
                throw AppException.BadRequest("File type is not allowed.");

            var header = new byte[MaxSignatureLength];
            var read = await dto.Content.ReadAtLeastAsync(header, header.Length, false, ct);

            if (!header.AsSpan(0, read).StartsWith(type.Signature))
                throw AppException.BadRequest("File content does not match its extension.");

            Directory.CreateDirectory(_options.RootPath);
            var storedName = $"{Guid.NewGuid():N}{ext}";

            try
            {
                await using var target = File.Create(GetFullPath(storedName));
                await target.WriteAsync(header.AsMemory(0, read), ct);
                await dto.Content.CopyToAsync(target, ct);
            }
            catch
            {
                DeleteFile(storedName);
                throw;
            }

            return storedName;
        }

        private string GetFullPath(string storedName) =>
            Path.Combine(_options.RootPath, Path.GetFileName(storedName));

        private void DeleteFile(string? storedName)
        {
            if (string.IsNullOrEmpty(storedName)) return;

            try { File.Delete(GetFullPath(storedName)); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static string? Clean(string? text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
