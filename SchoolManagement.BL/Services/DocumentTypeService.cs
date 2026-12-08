using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.EnrollmentDocuments;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;    


namespace SchoolManagement.BL.Services
{
    public interface IDocumentTypeService
    {
        Task<List<DocumentTypeDto>> GetAllAsync(
            CancellationToken ct = default);

        Task<DocumentTypeDto> GetByIdAsync(
            byte id, CancellationToken ct = default);

        Task<DocumentTypeDto> CreateAsync(
            DocumentTypeCreateDto dto, CancellationToken ct = default);

        Task<DocumentTypeDto> UpdateAsync(
            byte id, DocumentTypeUpdateDto dto, CancellationToken ct = default);

        Task DeleteAsync(
            byte id, CancellationToken ct = default);
    }

    public class DocumentTypeService : IDocumentTypeService
    {
        private readonly SchoolDbContext _db;

        public DocumentTypeService(SchoolDbContext db)
        {
            _db = db;
        }

        public async Task<List<DocumentTypeDto>> GetAllAsync(
            CancellationToken ct = default)
        {
            var documentTypes = await _db.DocumentTypes
                .AsNoTracking()
                .OrderBy(d => d.DocumentTypeId)
                .ToListAsync(ct);

            return documentTypes
                .Select(DocumentTypeDto.FromEntity)
                .ToList();
        }

        public async Task<DocumentTypeDto> GetByIdAsync(
            byte id, CancellationToken ct = default)
        {
            var documentType = await _db.DocumentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DocumentTypeId == id, ct)
                ?? throw AppException.NotFound("Document type was not found.");

            return DocumentTypeDto.FromEntity(documentType);
        }

        public async Task<DocumentTypeDto> CreateAsync(
            DocumentTypeCreateDto dto, CancellationToken ct = default)
        {
            var name = dto.Name.Trim();

            var exists = await _db.DocumentTypes
                .AnyAsync(d => d.Name == name, ct);

            if (exists)
                throw AppException.Conflict("A document type with this name already exists.");

            var documentType = new DocumentType
            {
                Name = name
            };

            _db.DocumentTypes.Add(documentType);

            await _db.SaveChangesAsync(ct);

            return DocumentTypeDto.FromEntity(documentType);
        }

        public async Task<DocumentTypeDto> UpdateAsync(
            byte id, DocumentTypeUpdateDto dto, CancellationToken ct = default)
        {
            var documentType = await _db.DocumentTypes
                .FirstOrDefaultAsync(d => d.DocumentTypeId == id, ct)
                ?? throw AppException.NotFound("Document type was not found.");

            var name = dto.Name.Trim();

            var exists = await _db.DocumentTypes
                .AnyAsync(d => d.DocumentTypeId != id && d.Name == name, ct);

            if (exists)
                throw AppException.Conflict("A document type with this name already exists.");

            documentType.Name = name;

            await _db.SaveChangesAsync(ct);

            return DocumentTypeDto.FromEntity(documentType);
        }

        public async Task DeleteAsync(
            byte id, CancellationToken ct = default)
        {
            var documentType = await _db.DocumentTypes
                .FirstOrDefaultAsync(d => d.DocumentTypeId == id, ct)
                ?? throw AppException.NotFound("Document type was not found.");

            var hasRelatedRecords =
                await _db.RegistrationDocumentRequirements
                    .AnyAsync(r => r.DocumentTypeId == id, ct)
                ||
                await _db.StudentDocuments
                    .AnyAsync(d => d.DocumentTypeId == id, ct);

            if (hasRelatedRecords)
                throw AppException.Conflict(
                    "The document type cannot be deleted because it is linked to registration requirements or student documents.");

            _db.DocumentTypes.Remove(documentType);

            await _db.SaveChangesAsync(ct);
        }
    }
}
