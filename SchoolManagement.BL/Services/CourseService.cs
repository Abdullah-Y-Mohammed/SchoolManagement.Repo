using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Courses;
using SchoolManagement.DAL.Entities;
using SchoolManagement.DAL.Data;

namespace SchoolManagement.BL.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllCourses(CancellationToken ct);
        Task<CourseDto> GetCourseByIdAsync(byte courseId, CancellationToken ct = default);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto dto, CancellationToken ct = default);
        Task<CourseDto> UpdateCourseAsync(byte courseId, UpdateCourseDto dto, CancellationToken ct = default);
        Task DeleteCourseAsync(byte courseId, CancellationToken ct = default);
    }

    public class CourseService : ICourseService
    {
        private readonly SchoolDbContext _dbContext;
        private readonly ICurrentUser _currentUser;
        public CourseService(SchoolDbContext dbContext, ICurrentUser currentUser)
        {
            _dbContext = dbContext;
            _currentUser = currentUser;
        }

        public async Task<List<CourseDto>> GetAllCourses(CancellationToken ct)
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .Select(s => new CourseDto
                { CourseId = s.CourseId,
                  Name = s.Name,
                  CreatedByUsername = s.CreatedByUser != null ? s.CreatedByUser.Username : null

                })
                .ToListAsync(ct);
        }


        public async Task<CourseDto> GetCourseByIdAsync(byte courseId, CancellationToken ct = default)
        {
            var course = await _dbContext.Courses
                .Where(c => c.CourseId == courseId)
                .Select(c => new CourseDto
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    CreatedByUsername = c.CreatedByUser != null ? c.CreatedByUser.Username : null
                })
                .FirstOrDefaultAsync(ct);
            if (course == null)
            {
                throw AppException.NotFound($"Course with ID {courseId} not found.");
            }
            return course;
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto, CancellationToken ct = default)
        {
            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                throw AppException.BadRequest("Course name is required.");

            if (await _dbContext.Courses.AnyAsync(c => c.Name == name, ct))
                throw AppException.Conflict($"Course '{name}' already exists.");

            var course = new Course
            {
                Name = name,
                CreatedByUserId = _currentUser.UserId
            };

            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync(ct);

            return await GetCourseByIdAsync(course.CourseId, ct);
        }

        public async Task<CourseDto> UpdateCourseAsync(byte courseId, UpdateCourseDto dto, CancellationToken ct = default)
        {
            var name = dto.Name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
                throw AppException.BadRequest("Course name is required.");

            var course = await _dbContext.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId, ct)
                ?? throw AppException.NotFound($"Course with ID {courseId} not found.");

            // استثناء السجل نفسه من فحص التكرار
            if (await _dbContext.Courses.AnyAsync(c => c.Name == name && c.CourseId != courseId, ct))
                throw AppException.Conflict($"Course '{name}' already exists.");

            course.Name = name;

            try
            {
                await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw AppException.Conflict($"Course '{name}' already exists.");
            }

            return await GetCourseByIdAsync(courseId, ct);
        }

        public async Task DeleteCourseAsync(byte courseId, CancellationToken ct = default)
        {
            var course = await _dbContext.Courses
                .FirstOrDefaultAsync(c => c.CourseId == courseId, ct)
                ?? throw AppException.NotFound($"Course with ID {courseId} not found.");

            if (await _dbContext.ClassCourses.AnyAsync(x => x.CourseId == courseId, ct))
                throw AppException.Conflict("Cannot delete a course that is linked to classes.");

            _dbContext.Courses.Remove(course);

            try
            {
                await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                throw AppException.Conflict("Cannot delete this course because it is in use.");
            }
        }
    }


    
}
