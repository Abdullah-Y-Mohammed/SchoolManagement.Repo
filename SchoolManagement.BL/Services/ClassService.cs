using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.DTOs.Classes;
using SchoolManagement.BL.Common;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
namespace SchoolManagement.BL.Services;


public interface IClassService
{
    Task<List<ClassDto>> GetAllAsync(
        CancellationToken ct = default);
    Task<ClassDto> GetByIdAsync(
        byte id,
        CancellationToken ct = default);
    Task<ClassDto> CreateAsync(
        CreateClassDto request,
        CancellationToken ct = default);
    Task<ClassDto> UpdateAsync(
        byte id,
        UpdateClassDto request,
        CancellationToken ct = default);
    Task DeleteAsync(
        byte id,
        CancellationToken ct = default);
}
public class ClassService : IClassService
{
    private readonly SchoolDbContext db;
    private readonly IHttpContextAccessor httpContextAccessor;

    public ClassService(SchoolDbContext context, IHttpContextAccessor accessor)
    {
        db = context;
        httpContextAccessor = accessor;
    }

    // Get All
    public async Task<List<ClassDto>> GetAllAsync(
        CancellationToken ct = default)
    {
        return await db.Classes
            .AsNoTracking()
            .Select(ClassDto.Projection)
            .ToListAsync(ct);
    }

    // Get By Id
    public async Task<ClassDto> GetByIdAsync(
        byte id,
        CancellationToken ct = default)
    {
        var result = await db.Classes
            .AsNoTracking()
            .Where(c => c.ClassId == id)
            .Select(ClassDto.Projection)
            .FirstOrDefaultAsync(ct);

        if (result == null)
            throw AppException.NotFound("Class not found.");

        return result;
    }

    // Create
    public async Task<ClassDto> CreateAsync(
        CreateClassDto request,
        CancellationToken ct = default)
    {
        var className = request.ClassName.Trim();

        if (string.IsNullOrWhiteSpace(className))
            throw AppException.BadRequest("Class name is required.");

        // Validate Stage
        var stageExists = await db.Stages
            .AnyAsync(s => s.StageId == request.StageId, ct);

        if (!stageExists)
            throw AppException.BadRequest("Invalid StageId.");

        // Validate Homeroom Teacher
        if (request.HomeroomTeacherId.HasValue)
        {
            var teacherExists = await db.Teachers
                .AnyAsync(t =>
                    t.TeacherId == request.HomeroomTeacherId.Value, ct);

            if (!teacherExists)
                throw AppException.BadRequest("Invalid HomeroomTeacherId.");
        }
        var userIdClaim = httpContextAccessor.HttpContext?
        .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int userId))
            throw AppException.BadRequest("Invalid user identity.");


        var newClass = new Class
        {
            StageId = request.StageId,
            ClassName = className,
            HomeroomTeacherId = request.HomeroomTeacherId,
            CreatedByUserId = userId
        };

        db.Classes.Add(newClass);

        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(newClass.ClassId, ct);
    }

    // Update
    public async Task<ClassDto> UpdateAsync(
        byte id,
        UpdateClassDto request,
        CancellationToken ct = default)
    {
        var className = request.ClassName.Trim();

        if (string.IsNullOrWhiteSpace(className))
            throw AppException.BadRequest("Class name is required.");

        var existingClass = await db.Classes
            .FirstOrDefaultAsync(c => c.ClassId == id, ct);

        if (existingClass == null)
            throw AppException.NotFound("Class not found.");

        // Validate Stage
        var stageExists = await db.Stages
            .AnyAsync(s => s.StageId == request.StageId, ct);

        if (!stageExists)
            throw AppException.BadRequest("Invalid StageId.");

        // Validate Homeroom Teacher
        if (request.HomeroomTeacherId.HasValue)
        {
            var teacherExists = await db.Teachers
                .AnyAsync(t =>
                    t.TeacherId == request.HomeroomTeacherId.Value, ct);

            if (!teacherExists)
                throw AppException.BadRequest("Invalid HomeroomTeacherId.");
        }

        existingClass.StageId = request.StageId;
        existingClass.ClassName = className;
        existingClass.HomeroomTeacherId = request.HomeroomTeacherId;

        await db.SaveChangesAsync(ct);

        return await GetByIdAsync(id, ct);
    }

    // Delete
    public async Task DeleteAsync(
        byte id,
        CancellationToken ct = default)
    {
        var existingClass = await db.Classes
            .FirstOrDefaultAsync(c => c.ClassId == id, ct);

        if (existingClass == null)
            throw AppException.NotFound("Class not found.");

        db.Classes.Remove(existingClass);

        await db.SaveChangesAsync(ct);
    }
}