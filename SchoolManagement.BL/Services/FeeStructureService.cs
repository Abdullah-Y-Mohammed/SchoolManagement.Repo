using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Fees;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.BL.Services
{
    public interface IFeeStructureService
    {
        Task<List<FeeStructureDto>> GetAllAsync(int? academicYearId, byte? classId, CancellationToken ct = default);
        Task<FeeStructureDto> GetByIdAsync(int feeStructureId, CancellationToken ct = default);
        Task<FeeStructureDto> CreateAsync(FeeStructureCreateDto dto, CancellationToken ct = default);
        Task<FeeStructureDto> UpdateAsync(int feeStructureId, FeeStructureUpdateDto dto, CancellationToken ct = default);
        Task DeleteAsync(int feeStructureId, CancellationToken ct = default);
    }

    public class FeeStructureService : IFeeStructureService
    {
        private readonly SchoolDbContext _context;
        private readonly ICurrentUser _currentUser;

        public FeeStructureService(SchoolDbContext context, ICurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<List<FeeStructureDto>> GetAllAsync(
            int? academicYearId, byte? classId, CancellationToken ct = default)
        {
            var query = _context.FeeStructures.AsNoTracking().AsQueryable();

            if (academicYearId.HasValue)
                query = query.Where(f => f.AcademicYearId == academicYearId.Value);

            if (classId.HasValue)
                query = query.Where(f => f.ClassId == classId.Value);

            return await query
                .OrderBy(f => f.AcademicYearId)
                .ThenBy(f => f.ClassId)
                .Select(FeeStructureDto.Projection)
                .ToListAsync(ct);
        }

        public async Task<FeeStructureDto> GetByIdAsync(int feeStructureId, CancellationToken ct = default)
        {
            return await _context.FeeStructures
                .AsNoTracking()
                .Where(f => f.FeeStructureId == feeStructureId)
                .Select(FeeStructureDto.Projection)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("Fee structure not found.");
        }

        public async Task<FeeStructureDto> CreateAsync(FeeStructureCreateDto dto, CancellationToken ct = default)
        {
            var classId = dto.ClassId!.Value;
            var yearId = dto.AcademicYearId!.Value;
            var total = dto.TotalAmount!.Value;

            EnsureTwoDecimals(total);

            if (!await _context.Classes.AnyAsync(c => c.ClassId == classId, ct))
                throw AppException.NotFound("Class not found.");

            if (!await _context.AcademicYears.AnyAsync(y => y.AcademicYearId == yearId, ct))
                throw AppException.NotFound("Academic year not found.");

            if (await _context.FeeStructures.AnyAsync(
                    f => f.ClassId == classId && f.AcademicYearId == yearId, ct))
                throw AppException.Conflict("A fee structure already exists for this class and academic year.");

            var entity = new FeeStructure
            {
                ClassId = classId,
                AcademicYearId = yearId,
                TotalAmount = total,
                NumberOfInstallments = dto.NumberOfInstallments!.Value,
                CreatedByUserId = _currentUser.UserId
            };

            _context.FeeStructures.Add(entity);
            await _context.SaveChangesAsync(ct);

            return await GetByIdAsync(entity.FeeStructureId, ct);
        }
        public async Task<FeeStructureDto> UpdateAsync(
            int feeStructureId, FeeStructureUpdateDto dto, CancellationToken ct = default)
        {
            var total = dto.TotalAmount!.Value;
            EnsureTwoDecimals(total);

            var entity = await _context.FeeStructures
                .FirstOrDefaultAsync(f => f.FeeStructureId == feeStructureId, ct)
                ?? throw AppException.NotFound("Fee structure not found.");

            entity.TotalAmount = total;
            entity.NumberOfInstallments = dto.NumberOfInstallments!.Value;

            await _context.SaveChangesAsync(ct);
            return await GetByIdAsync(feeStructureId, ct);
        }

        public async Task DeleteAsync(int feeStructureId, CancellationToken ct = default)
        {
            var entity = await _context.FeeStructures
                .FirstOrDefaultAsync(f => f.FeeStructureId == feeStructureId, ct)
                ?? throw AppException.NotFound("Fee structure not found.");

            if (await _context.Fees.AnyAsync(f => f.FeeStructureId == feeStructureId, ct))
                throw AppException.Conflict("Cannot delete a fee structure that is already used by enrollments.");

            _context.FeeStructures.Remove(entity);
            await _context.SaveChangesAsync(ct);
        }

        private static void EnsureTwoDecimals(decimal amount)
        {
            if (decimal.Round(amount, 2) != amount)
                throw AppException.BadRequest("Amount cannot have more than two decimal places.");
        }
    }
}
