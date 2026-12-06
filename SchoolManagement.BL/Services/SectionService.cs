using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Sections;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
namespace SchoolManagement.BL.Services
{
   
    public interface ISectionService
    {
        Task<List<SectionDto>> GetAllAsync(CancellationToken ct);
        Task<SectionDto> GetByIdAsync(byte id, CancellationToken ct);
        Task<SectionDto> CreateAsync(CreateSectionDto request, CancellationToken ct);
        Task<SectionDto> UpdateAsync(byte id, UpdateSectionDto request, CancellationToken ct);
        Task DeleteAsync(byte id, CancellationToken ct);
    }

    public class SectionService : ISectionService
    {
        private readonly SchoolDbContext db;
        private readonly IHttpContextAccessor httpContextAccessor;

        public SectionService(SchoolDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            this.db = db;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<SectionDto>> GetAllAsync(CancellationToken ct)
        {
            return await db.Sections
                .AsNoTracking()
                .Select(SectionDto.Projection)
                .ToListAsync(ct);
        }

        public async Task<SectionDto> CreateAsync(CreateSectionDto request, CancellationToken ct)
        {
            var SectionName = request.SectionName.Trim();
            if (string.IsNullOrWhiteSpace(SectionName))
            {
                throw AppException.BadRequest("Section Name is required");
            }
            var ClassExists = await db.Classes
            .AnyAsync(c => c.ClassId == request.ClassId, ct);
            if (!ClassExists)
            {
                throw AppException.BadRequest("Class not found.");
            }
            var userIdClaim = httpContextAccessor.HttpContext?
        .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                throw AppException.BadRequest("Invalid user identity.");

            var section = new Section
            {
                SectionName = request.SectionName,
                ClassId = request.ClassId,
                CreatedByUserId = userId
            };
            db.Sections.Add(section);
            await db.SaveChangesAsync(ct);
            return await db.Sections
                .AsNoTracking()
                .Where(s => s.SectionId == section.SectionId)
                .Select(SectionDto.Projection)
                .FirstOrDefaultAsync(ct) ?? throw AppException.BadRequest("Failed to create section.");
        }

        public async Task<SectionDto> GetByIdAsync(byte id, CancellationToken ct)
        {
            return await db.Sections
                .AsNoTracking()
                .Where(s => s.SectionId == id)
                .Select(SectionDto.Projection)
                .FirstOrDefaultAsync(ct) ?? throw AppException.NotFound($"Section with ID {id} not found.");
        }

        public async Task<SectionDto> UpdateAsync(byte id, UpdateSectionDto request, CancellationToken ct)
        {
            var section = await db.Sections.FindAsync(new object[] { id }, ct)
                ?? throw AppException.NotFound($"Section with ID {id} not found.");

            if (section.ClassId != request.ClassId &&
                !await db.Classes.AnyAsync(c => c.ClassId == request.ClassId, ct))
                throw AppException.BadRequest("Class not found.");

            section.SectionName = request.SectionName.Trim();
            section.ClassId = request.ClassId;

            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                throw AppException.Conflict("Section name already exists in this class.");
            }

            return await db.Sections
                .AsNoTracking()
                .Where(s => s.SectionId == id)
                .Select(SectionDto.Projection)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound($"Section with ID {id} not found.");
        }

        public async Task DeleteAsync(byte id, CancellationToken ct)
        {
            var section = await db.Sections.FindAsync(new object[] { id }, ct);
            if (section == null)
            {
                throw  AppException.NotFound($"Section with ID {id} not found.");
            }
            db.Sections.Remove(section);
            await db.SaveChangesAsync(ct);
        }
    }
}
