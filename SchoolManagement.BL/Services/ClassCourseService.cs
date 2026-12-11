using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Courses;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.Services
{
    public interface IClassCourseService
    {
        Task<List<ClassCourseDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClassCourseDto?> GetByIdAsync(int classCourseId, CancellationToken ct = default);
        Task<ClassCourseDto> CreateClassCourseAsync(CreateClassCourseDto dto, CancellationToken ct = default);
        Task<ClassCourseDto?> UpdateAsync(int classCourseId, UpdateClassCourseDto dto, CancellationToken ct = default);
        Task DeleteAsync(int classCourseId, CancellationToken ct = default);
    }

    public class ClassCourseService : IClassCourseService
    {
        private readonly SchoolDbContext _dbContext;
        private readonly ICurrentUser _currentUser;
        public ClassCourseService(SchoolDbContext dbContext,ICurrentUser currentUser)
        {
            _dbContext = dbContext;
            _currentUser = currentUser;
        }
        public async Task<List<ClassCourseDto>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.ClassCourses
            .Select(cc => new ClassCourseDto
            {
                ClassCourseId = cc.ClassCourseId,
                CourseId = cc.CourseId,
                CourseName = cc.Course.Name,
                ClassId = cc.ClassId,
                ClassName = cc.Class.ClassName,
                Code = cc.Code,
                Description = cc.Description,
                IsActive = cc.IsActive,
                CreatedByUserName = cc.CreatedByUser != null
                    ? cc.CreatedByUser.Username
                    : null
            })
            .ToListAsync(ct);
        }

        public async Task<ClassCourseDto?> GetByIdAsync(int classCourseId, CancellationToken ct = default)
        {
            var classCourse = await _dbContext.ClassCourses
                .Where(cc => cc.ClassCourseId == classCourseId)
                .Select(cc => new ClassCourseDto
                {
                    ClassCourseId = cc.ClassCourseId,
                    CourseId = cc.CourseId,
                    CourseName = cc.Course.Name,
                    ClassId = cc.ClassId,
                    ClassName = cc.Class.ClassName,
                    Code = cc.Code,
                    Description = cc.Description,
                    IsActive = cc.IsActive,
                    CreatedByUserName = cc.CreatedByUser != null
                        ? cc.CreatedByUser.Username
                        : null
                })
                .FirstOrDefaultAsync(ct);
            if (classCourse == null)
            {
                return null;
            }
            return new ClassCourseDto
            {
                ClassCourseId = classCourse.ClassCourseId,
                CourseId = classCourse.CourseId,
                CourseName = classCourse.CourseName,
                ClassId = classCourse.ClassId,
                ClassName = classCourse.ClassName,
                Code = classCourse.Code,
                Description = classCourse.Description,
                IsActive = classCourse.IsActive,
                CreatedByUserName = classCourse.CreatedByUserName!= null
                    ? classCourse.CreatedByUserName
                    : null
            };
        }


        public async Task<ClassCourseDto> CreateClassCourseAsync(CreateClassCourseDto dto, CancellationToken ct = default)
        {
            var code = dto.Code?.Trim();
            if (string.IsNullOrWhiteSpace(code))
                throw AppException.BadRequest("Code is required.");

            var course = await _dbContext.Courses
                .AsNoTracking()
                .Where(c => c.CourseId == dto.CourseId)
                .Select(c => new { c.CourseId, c.Name })
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound($"Course with ID {dto.CourseId} does not exist.");

            var cls = await _dbContext.Classes
                .AsNoTracking()
                .Where(c => c.ClassId == dto.ClassId)
                .Select(c => new { c.ClassId, c.ClassName })   // عدّل Name حسب خاصية Class
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound($"Class with ID {dto.ClassId} does not exist.");

            if (await _dbContext.ClassCourses.AnyAsync(
                    x => x.CourseId == dto.CourseId && x.ClassId == dto.ClassId, ct))
                throw AppException.Conflict("This course is already linked to this class.");

            if (await _dbContext.ClassCourses.AnyAsync(x => x.Code == code, ct))
                throw AppException.Conflict($"Code '{code}' is already in use.");

            var entity = new ClassCourse
            {
                CourseId = course.CourseId,
                ClassId = cls.ClassId,
                Code = code,
                Description = dto.Description?.Trim(),
                IsActive = true,
                CreatedByUserId = _currentUser.UserId
            };

            _dbContext.ClassCourses.Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // تعارض مع القيد الفريد عند تزامن طلبين
                throw AppException.Conflict("This link already exists.");
            }

            return new ClassCourseDto()
            { 
                ClassCourseId = entity.ClassCourseId,
                CourseId = course.CourseId,
                CourseName = course.Name,
                ClassId = cls.ClassId,
                ClassName = cls.ClassName,
                Code = entity.Code,
                Description = entity.Description,
                IsActive = entity.IsActive
            };
        }

        
        public async Task<ClassCourseDto?> UpdateAsync(int classCourseId, UpdateClassCourseDto dto, CancellationToken ct = default)
        {
            var code = dto.Code?.Trim();
            if (string.IsNullOrWhiteSpace(code))
                throw AppException.BadRequest("Code is required.");

            var entity = await _dbContext.ClassCourses
                .FirstOrDefaultAsync(x => x.ClassCourseId == classCourseId, ct)
                ?? throw AppException.NotFound($"ClassCourse with ID {classCourseId} not found.");

            if (await _dbContext.ClassCourses.AnyAsync(
                    x => x.Code == code && x.ClassCourseId != classCourseId, ct))
                throw AppException.Conflict($"Code '{code}' is already in use.");

            entity.Code = code;
            entity.Description = dto.Description?.Trim();
            entity.IsActive = dto.IsActive;

            try
            {
                await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw AppException.Conflict($"Code '{code}' is already in use.");
            }

            return await GetByIdAsync(classCourseId, ct);   // دالة القراءة عندك
        }

        public async Task DeleteAsync(int classCourseId, CancellationToken ct = default)
        {
            var entity = await _dbContext.ClassCourses
                .FirstOrDefaultAsync(x => x.ClassCourseId == classCourseId, ct)
                ?? throw AppException.NotFound($"ClassCourse with ID {classCourseId} not found.");

            if (await _dbContext.CourseOfferings.AnyAsync(o => o.ClassCourseId == classCourseId, ct))
                throw AppException.Conflict(
                    "This course has offerings. Deactivate it instead of deleting.");

            _dbContext.ClassCourses.Remove(entity);

            try
            {
                await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw AppException.Conflict("Cannot delete this record because it is in use.");
            }
        }
    }
}
