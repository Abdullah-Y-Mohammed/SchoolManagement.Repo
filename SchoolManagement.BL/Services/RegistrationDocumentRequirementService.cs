using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.EnrollmentDocuments;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.BL.Services
{
    public interface IRegistrationDocumentRequirementService
    {
        Task<List<RegistrationDocumentRequirementDto>> GetAllAsync(
            CancellationToken ct = default);

        Task<List<RegistrationDocumentRequirementDto>> GetByStageIdAsync(
            byte stageId, CancellationToken ct = default);

        Task<RegistrationDocumentRequirementDto> GetByIdAsync(
            int id, CancellationToken ct = default);

        Task<RegistrationDocumentRequirementDto> CreateAsync(
            CreateRegistrationDocumentRequirementDto dto,
            CancellationToken ct = default);

        Task<RegistrationDocumentRequirementDto> UpdateAsync(
            int id,
            UpdateRegistrationDocumentRequirementDto dto,
            CancellationToken ct = default);

        Task DeleteAsync(int id, CancellationToken ct = default);
    }


    public class RegistrationDocumentRequirementService
    : IRegistrationDocumentRequirementService
    {
        private readonly SchoolDbContext _db;

        public RegistrationDocumentRequirementService(SchoolDbContext db)
        {
            _db = db;
        }

        public async Task<List<RegistrationDocumentRequirementDto>> GetAllAsync(
            CancellationToken ct = default)
        {
            var requirements = await _db.RegistrationDocumentRequirements
                .OrderBy(r => r.StageId)
                .ThenBy(r => r.DocumentTypeId)
                .Select(RegistrationDocumentRequirementDto.Projection)
                .ToListAsync(ct);

            return requirements;

        }

        public async Task<List<RegistrationDocumentRequirementDto>> GetByStageIdAsync(
            byte stageId, CancellationToken ct = default)
        {
            var stageExists = await _db.Stages
                .AnyAsync(s => s.StageId == stageId, ct);

            if (!stageExists)
                throw AppException.NotFound("Stage was not found.");

            var requirements = await _db.RegistrationDocumentRequirements
                .Where(r => r.StageId == stageId)
                .OrderBy(r => r.Stage.StageName)
                .ThenBy(r => r.DocumentType.Name)
                .Select(RegistrationDocumentRequirementDto.Projection)
                .ToListAsync(ct);

            return requirements;
        }

        public async Task<RegistrationDocumentRequirementDto> GetByIdAsync(
            int id, CancellationToken ct = default)
        {
            var requirement = await _db.RegistrationDocumentRequirements
                .Where(r => r.RequirementId == id)
                .Select(RegistrationDocumentRequirementDto.Projection)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound(
                    "Registration document requirement was not found.");

            return requirement;
        }

        public async Task<RegistrationDocumentRequirementDto> CreateAsync(
            CreateRegistrationDocumentRequirementDto dto,
            CancellationToken ct = default)
        {
            var stageExists = await _db.Stages
                .AnyAsync(s => s.StageId == dto.StageId, ct);

            if (!stageExists)
                throw AppException.NotFound("Stage was not found.");

            var documentTypeExists = await _db.DocumentTypes
                .AnyAsync(d => d.DocumentTypeId == dto.DocumentTypeId, ct);

            if (!documentTypeExists)
                throw AppException.NotFound("Document type was not found.");

            var exists = await _db.RegistrationDocumentRequirements
                .AnyAsync(r =>
                    r.StageId == dto.StageId &&
                    r.DocumentTypeId == dto.DocumentTypeId, ct);

            if (exists)
                throw AppException.Conflict(
                    "This document type is already registered for this stage.");

            var requirement = new RegistrationDocumentRequirement
            {
                StageId = dto.StageId,
                DocumentTypeId = dto.DocumentTypeId,
                IsRequired = dto.IsRequired
            };

            _db.RegistrationDocumentRequirements.Add(requirement);

            await _db.SaveChangesAsync(ct);

            return await GetByIdAsync(requirement.RequirementId, ct);
        }

        public async Task<RegistrationDocumentRequirementDto> UpdateAsync(
            int id,
            UpdateRegistrationDocumentRequirementDto dto,
            CancellationToken ct = default)
        {
            var requirement = await _db.RegistrationDocumentRequirements
                .FirstOrDefaultAsync(r => r.RequirementId == id, ct)
                ?? throw AppException.NotFound(
                    "Registration document requirement was not found.");

            var stageExists = await _db.Stages
                .AnyAsync(s => s.StageId == dto.StageId, ct);

            if (!stageExists)
                throw AppException.NotFound("Stage was not found.");

            var documentTypeExists = await _db.DocumentTypes
                .AnyAsync(d => d.DocumentTypeId == dto.DocumentTypeId, ct);

            if (!documentTypeExists)
                throw AppException.NotFound("Document type was not found.");

            var duplicateExists = await _db.RegistrationDocumentRequirements
                .AnyAsync(r =>
                r.RequirementId != id &&
                r.StageId == dto.StageId &&
                r.DocumentTypeId == dto.DocumentTypeId, ct);

            if (duplicateExists)
                throw AppException.Conflict(
                    "This document type is already registered for this stage.");

            requirement.StageId = dto.StageId;
            requirement.DocumentTypeId = dto.DocumentTypeId;
            requirement.IsRequired = dto.IsRequired;

            await _db.SaveChangesAsync(ct);

            return await GetByIdAsync(requirement.RequirementId, ct);
        }

        public async Task DeleteAsync(
            int id, CancellationToken ct = default)
        {
            var requirement = await _db.RegistrationDocumentRequirements
                .FirstOrDefaultAsync(r => r.RequirementId == id, ct)
                ?? throw AppException.NotFound(
                    "Registration document requirement was not found.");

            _db.RegistrationDocumentRequirements.Remove(requirement);

            await _db.SaveChangesAsync(ct);
        }
    }
}
