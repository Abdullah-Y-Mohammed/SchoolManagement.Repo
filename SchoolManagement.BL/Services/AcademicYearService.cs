using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Academic.AcademicYears;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System.Linq.Expressions;
using System.Security.Claims;


namespace SchoolManagement.BL.Services
{
    public interface IAcademicYearService
    {
        Task<List<AcademicYearDto>> GetAllAsync(CancellationToken ct = default);

        Task<AcademicYearDto> GetByIdAsync(int id, CancellationToken ct = default);

        Task<AcademicYearDto> GetActiveAsync(CancellationToken ct = default);

        Task<AcademicYearDto> CreateAsync(
            CreateAcademicYearDto dto, CancellationToken ct = default);

        Task<AcademicYearDto> UpdateAsync(
            int id, UpdateAcademicYearDto dto, CancellationToken ct = default);

        Task ActivateAsync(int id, CancellationToken ct = default);

        Task DeactivateAsync(int id, CancellationToken ct = default);

        Task DeleteAsync(int id, CancellationToken ct = default);
    }

    public class AcademicYearService : IAcademicYearService
    {
        private readonly SchoolDbContext _db;
        private readonly IHttpContextAccessor accessor;
        public AcademicYearService(SchoolDbContext db, IHttpContextAccessor accessor)
        {
            _db = db;
            this.accessor = accessor;
        }

        public async Task<List<AcademicYearDto>> GetAllAsync(CancellationToken ct = default)
        {
            var academicYears = await _db.AcademicYears
                .AsNoTracking()
                .OrderByDescending(y => y.StartDate)
                .ToListAsync(ct);
            return academicYears.Select(AcademicYearDto.FromEntity).ToList();
        }
        public async Task<AcademicYearDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var academicyear = await _db.AcademicYears
            .AsNoTracking()
            .FirstOrDefaultAsync(y=>y.AcademicYearId == id,ct) ?? throw AppException.NotFound("Academic Year is not found");
            return AcademicYearDto.FromEntity(academicyear);
        }
        public async Task<AcademicYearDto> GetActiveAsync(CancellationToken ct = default) 
 {         var activeyear = await _db.AcademicYears
                .AsNoTracking()
                .FirstOrDefaultAsync(y=>y.IsActive,ct)
            ?? throw AppException.NotFound("There is no Active Academic Year");
            return AcademicYearDto.FromEntity(activeyear);
}
        public async Task<AcademicYearDto> CreateAsync(
            CreateAcademicYearDto dto, CancellationToken ct = default)
        {
            var userIdClaim = accessor.HttpContext?
            .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                throw AppException.BadRequest("Invalid user identity.");

            var name = dto.Name.Trim();

            if (await _db.AcademicYears.AnyAsync(y => y.Name == name, ct))
                throw AppException.Conflict($"Academic Year'{name}' Alraedy Exist");

            var entity = new AcademicYear
            {
                Name = name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = false, 
                CreatedByUserId = userId
            };

            _db.AcademicYears.Add(entity);
            await _db.SaveChangesAsync(ct);

            return AcademicYearDto.FromEntity(entity);
        }

        public async Task<AcademicYearDto> UpdateAsync(
            int id, UpdateAcademicYearDto dto, CancellationToken ct = default)
        {
            var entity = await _db.AcademicYears.FirstOrDefaultAsync(y => y.AcademicYearId == id, ct)
                         ?? throw AppException.NotFound("Academic Year is not found");

            var name = dto.Name.Trim();

            if (await _db.AcademicYears.AnyAsync(y => y.Name == name && y.AcademicYearId != id, ct))
                throw AppException.Conflict($"Academic Year '{name}' already exists.");

            entity.Name = name;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;

            await _db.SaveChangesAsync(ct);

            return AcademicYearDto.FromEntity(entity);
        }

        public async Task ActivateAsync(int id, CancellationToken ct = default)
        {
            if (!await _db.AcademicYears.AnyAsync(y => y.AcademicYearId == id, ct))
                throw AppException.NotFound("Academic Year is not found");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            await _db.AcademicYears
                .Where(y => y.IsActive && y.AcademicYearId != id)
                .ExecuteUpdateAsync(s => s.SetProperty(y => y.IsActive, false), ct);

            await _db.AcademicYears
                .Where(y => y.AcademicYearId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(y => y.IsActive, true), ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeactivateAsync(int id, CancellationToken ct = default)
        {
            var affected = await _db.AcademicYears
                .Where(y => y.AcademicYearId == id)
                .ExecuteUpdateAsync(s => s.SetProperty(y => y.IsActive, false), ct);

            if (affected == 0)
                throw AppException.NotFound("Academic Year is not found");
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var info = await _db.AcademicYears
                .AsNoTracking()
                .Where(y => y.AcademicYearId == id)
                .Select(y => new
                {
                    y.IsActive,
                    HasTerms = y.AcademicTerms.Any(),
                    HasEnrollments = y.Enrollments.Any(),
                    HasFeeStructures = y.FeeStructures.Any()
                })
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Academic Year is not found");

            if (info.IsActive)
                throw AppException.Conflict("Academic Year is active and cannot be deleted. Deactivate it first.");

            if (info.HasTerms || info.HasEnrollments || info.HasFeeStructures)
                throw AppException.Conflict("Academic Year cannot be deleted as it is associated with data (classes, enrollments, or fees).");

            try
            {
                await _db.AcademicYears
                    .Where(y => y.AcademicYearId == id)
                    .ExecuteDeleteAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw AppException.Conflict("Academic Year cannot be deleted as it is associated with data (classes, enrollments, or fees).");
            }
        }
    }
}
