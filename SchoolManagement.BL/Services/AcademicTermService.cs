using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Academic.AcademicTerms;
using SchoolManagement.BL.DTOs.Academic.AcademicYears;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System.Security.Claims;


namespace SchoolManagement.BL.Services
{
    public interface IAcademicTermService
    {
        Task<List<AcademicTermDto>> GetAllAsync(CancellationToken ct = default);
        Task<AcademicTermDto> GetByIdAsync(int id ,CancellationToken ct = default);
        Task<AcademicTermDto> CreateAsync(CreateAcademicTermDto dto,CancellationToken ct = default);
        Task<AcademicTermDto> UpdateAsync(int id, UpdateAcademicTermDto dto,CancellationToken ct = default);
        Task DeleteAsync(int id, CancellationToken ct = default);
    }

    public class AcademicTermService : IAcademicTermService
    {
        private readonly SchoolDbContext _db;
        private readonly IHttpContextAccessor _accessor;

        public AcademicTermService(SchoolDbContext db, IHttpContextAccessor accessor)
        {
            _db = db;
            _accessor = accessor;
        }

        public async Task<List<AcademicTermDto>> GetAllAsync(CancellationToken ct = default)
        {
            var academicTerms = await _db.AcademicTerms
                .AsNoTracking()
                .OrderBy(t => t.AcademicYearId)
                .ThenBy(t => t.TermOrder)
                .ToListAsync(ct);
            return academicTerms.Select(AcademicTermDto.FromEntity).ToList();
        }

        public async Task<AcademicTermDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var term = await _db.AcademicTerms
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.AcademicTermId == id, ct)
                ?? throw AppException.NotFound("Academic term not found.");

            return AcademicTermDto.FromEntity(term);
        }

        public async Task<AcademicTermDto> CreateAsync(CreateAcademicTermDto dto, CancellationToken ct = default)
        {
            var userIdClaim = _accessor.HttpContext?
           .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                throw AppException.BadRequest("Invalid user identity.");

            var name = dto.Name.Trim();

            var year = await _db.AcademicYears
            .AsNoTracking()
            .FirstOrDefaultAsync(y => y.AcademicYearId == dto.AcademicYearId, ct)
            ?? throw AppException.NotFound("Academic year not found.");

            if (!year.IsActive)
                throw AppException.Conflict("Cannot create term for an inactive academic year.");

            await ValidateAsync(null, dto.AcademicYearId, name, dto.StartDate, dto.EndDate, dto.TermOrder,ct);

            var term = new AcademicTerm
            {
                AcademicYearId = dto.AcademicYearId,
                Name = name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TermOrder = dto.TermOrder,
                CreatedByUserId = userId
            };

            _db.AcademicTerms.Add(term);
            await _db.SaveChangesAsync();

            return AcademicTermDto.FromEntity(term);
        }

        public async Task<AcademicTermDto> UpdateAsync(int id, UpdateAcademicTermDto dto, CancellationToken ct = default)
        {
            var term = await _db.AcademicTerms.FirstOrDefaultAsync(t => t.AcademicTermId == id, ct)
                ?? throw AppException.NotFound("Academic term not found.");

            var name = dto.Name.Trim();

            await ValidateAsync(id, term.AcademicYearId, name, dto.StartDate, dto.EndDate, dto.TermOrder,ct);

            term.Name = name;
            term.StartDate = dto.StartDate;
            term.EndDate = dto.EndDate;
            term.TermOrder = dto.TermOrder;

            await _db.SaveChangesAsync();

            return AcademicTermDto.FromEntity(term);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var term = await _db.AcademicTerms.FirstOrDefaultAsync(t => t.AcademicTermId == id, ct)
                ?? throw AppException.NotFound("Academic term not found.");

            if (await _db.CourseOfferings.AnyAsync(o => o.AcademicTermId == id, ct))
                throw AppException.Conflict("Cannot delete academic term because it has associated course offerings.");

            _db.AcademicTerms.Remove(term);
            await _db.SaveChangesAsync(ct);
        }

        private async Task ValidateAsync(int? currentId, int yearId, string name,
            DateOnly start, DateOnly end, byte order,CancellationToken ct)
        {
            if (start >= end)
                throw AppException.BadRequest("StartDate must be before EndDate.");

            var siblings = _db.AcademicTerms
                .Where(t => t.AcademicYearId == yearId && t.AcademicTermId != currentId);

            if (await siblings.AnyAsync(t => t.Name == name,ct))
                throw AppException.Conflict("Term name is already in use for this academic year.");

            if (await siblings.AnyAsync(t => t.TermOrder == order,ct))
                throw AppException.Conflict("Term order is already in use for this academic year.");

            if (await siblings.AnyAsync(t => start <= t.EndDate && end >= t.StartDate,ct))
                throw AppException.Conflict("Term period overlaps with another term in the same academic year.");
        }

    }
}
