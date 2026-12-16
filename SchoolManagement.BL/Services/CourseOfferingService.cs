using SchoolManagement.BL.DTOs.Courses;
using SchoolManagement.DAL.Data;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using System.Diagnostics.Contracts;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.Services
{
    public interface ICourseOfferingService
    {
        Task<List<CourseOfferingDto>> GetAllAsync(CancellationToken ct);
        Task<CourseOfferingDto> GetByIdAsync(int courseOfferingId, CancellationToken ct);
        Task<CourseOfferingDto> CreateCourseOfferingAsync(CreateCourseOfferingDto dto, CancellationToken ct);
        Task<CourseOfferingDto> UpdateCourseOfferingAsync(int courseOfferingId, UpdateCourseOfferingDto dto, CancellationToken ct);
        Task DeleteAsync(int courseOfferingId, CancellationToken ct);
    }

    public class CourseOfferingService : ICourseOfferingService
    {
        private readonly SchoolDbContext _context;
        private readonly ICurrentUser _currentUser;
        public CourseOfferingService(SchoolDbContext context, ICurrentUser currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }
        public async Task<List<CourseOfferingDto>> GetAllAsync(CancellationToken ct)
        {
            return await _context.CourseOfferings
                .Select(co => new CourseOfferingDto
                {
                    CourseOfferingId = co.CourseOfferingId,
                    AcademicTermId = co.AcademicTermId,
                    ClassCourseId = co.ClassCourseId,
                    ClassName = co.ClassCourse.Class.ClassName,
                    CourseName = co.ClassCourse.Course.Name,
                    TermName = co.AcademicTerm.Name,
                    TermOrder = co.AcademicTerm.TermOrder,
                    CreatedByUserId = co.CreatedByUserId 
                })
                .ToListAsync(ct);
        }

        public async Task<CourseOfferingDto> GetByIdAsync(int courseOfferingId, CancellationToken ct)
        {
            var courseOffering = await _context.CourseOfferings
                .Where(co => co.CourseOfferingId == courseOfferingId)
                .Select(co => new CourseOfferingDto
                {
                    CourseOfferingId = co.CourseOfferingId,
                    AcademicTermId = co.AcademicTermId,
                    ClassCourseId = co.ClassCourseId,
                    ClassName = co.ClassCourse.Class.ClassName,
                    CourseName = co.ClassCourse.Course.Name,
                    TermName = co.AcademicTerm.Name,
                    TermOrder = co.AcademicTerm.TermOrder,
                    CreatedByUserId = co.CreatedByUserId 
                })
                .FirstOrDefaultAsync(ct)?? throw AppException.NotFound("Course offering not found");
            return courseOffering;
        }

        public async Task<CourseOfferingDto> CreateCourseOfferingAsync(CreateCourseOfferingDto dto, CancellationToken ct)
        {
            var ClassCourseId = dto.ClassCourseId ?? throw AppException.BadRequest("ClassCourseId is required.");
            var AcademicTermId = dto.AcademicTermId ?? throw AppException.BadRequest("AcademicTermId is required.");

            var IsClassCourseExist = await _context.ClassCourses
            .AnyAsync(course => course.ClassCourseId == ClassCourseId);

            var IsAcademicTermExist = await _context.AcademicTerms
                .AnyAsync(term => term.AcademicTermId == AcademicTermId);

            if (!IsClassCourseExist && !IsAcademicTermExist)
            {
                throw AppException.NotFound("ClassCourseId and AcademicTermId are not found");
            }
            else if (!IsClassCourseExist)
            {
                throw AppException.NotFound("ClassCourseId is not found");
            }
            else if (!IsAcademicTermExist)
            {
                throw AppException.NotFound("AcademicTermId is not found");
            }

            var IsAcademicYearActive = await _context.AcademicTerms
            .AnyAsync(at =>
            at.AcademicTermId == AcademicTermId &&
            at.AcademicYear.IsActive, ct);
            if (!IsAcademicYearActive)
            {
                throw AppException.BadRequest("Cannot create course offering for an inactive academic year.");
            }

            var courseOffering = new CourseOffering
            {
                ClassCourseId = ClassCourseId,
                AcademicTermId = AcademicTermId,
                CreatedByUserId = _currentUser.UserId
            };

            _context.CourseOfferings.Add(courseOffering);
            await _context.SaveChangesAsync(ct);
            return await GetByIdAsync(courseOffering.CourseOfferingId, ct);
        }
        public async Task<CourseOfferingDto> UpdateCourseOfferingAsync(int courseOfferingId, UpdateCourseOfferingDto dto, CancellationToken ct)
        {
            var courseOffering = await _context.CourseOfferings
                .FirstOrDefaultAsync(co => co.CourseOfferingId == courseOfferingId, ct) ?? throw AppException.NotFound("Course offering not found");
            if (!await _context.ClassCourses
            .AnyAsync(cc => cc.ClassCourseId == dto.ClassCourseId, ct))
            {
                throw AppException.BadRequest("ClassCourseId does not exist.");
            }

            if (!await _context.AcademicTerms
                .AnyAsync(at => at.AcademicTermId == dto.AcademicTermId, ct))
            {
                throw AppException.BadRequest("AcademicTermId does not exist.");
            }
            var IsAcademicYearActive = await _context.AcademicTerms
            .AnyAsync(at =>
            at.AcademicTermId == dto.AcademicTermId &&
            at.AcademicYear.IsActive, ct);
            if (!IsAcademicYearActive)
            {
                throw AppException.BadRequest("Cannot update course offering for an inactive academic year.");
            }
            courseOffering.ClassCourseId = dto.ClassCourseId;
            courseOffering.AcademicTermId = dto.AcademicTermId;
            await _context.SaveChangesAsync(ct);
            return await GetByIdAsync(courseOffering.CourseOfferingId, ct);
        }
        public async Task DeleteAsync(int courseOfferingId, CancellationToken ct)
        {
            var courseOffering = await _context.CourseOfferings
                .FirstOrDefaultAsync(co => co.CourseOfferingId == courseOfferingId, ct) ?? throw AppException.NotFound("Course offering not found");
            _context.CourseOfferings.Remove(courseOffering);
            await _context.SaveChangesAsync(ct);
        }
    }
}
