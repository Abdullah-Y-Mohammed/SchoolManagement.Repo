using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.DTOs;
using SchoolManagement.BL.DTOs.Courses;
using SchoolManagement.DAL.Data;
using SchoolManagement.BL.Enums;
using SchoolManagement.BL.Common;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.Services
{
    public interface IStudentCourseEnrollmentService
    {
        Task<List<StudentCourseEnrollmentDTO>> GetAllStudentCourseEnrollmentAsync(CancellationToken ct = default);
        Task<StudentCourseEnrollmentDTO> EntollmentStudentToCourseAsync(CreateStudentCourseEnrollmentDTO dto,CancellationToken ct = default);
        Task<StudentCourseEnrollmentDTO> GetStudentCourseEnrollmentByIDAsync(int ID,CancellationToken ct = default);
        Task<StudentCourseEnrollmentDTO> UpdateStudentCourseEnrollmentAsync(int ID,UpdateStudentCourseEnrollmentDTO dto,CancellationToken ct = default);
        Task DeleteEnrollmentToCourseAsync(int ID,CancellationToken ct = default);
    }

    public class StudentCourseEnrollmentService : IStudentCourseEnrollmentService
    {
        private readonly SchoolDbContext _context;
        private readonly ICurrentUser _current;

        public StudentCourseEnrollmentService( ICurrentUser current,SchoolDbContext context)
        {
            _current = current;
            _context = context;
        }

        public async Task<List<StudentCourseEnrollmentDTO>> GetAllStudentCourseEnrollmentAsync(CancellationToken ct = default)
        {
            return await _context.StudentCourseEnrollments
                .AsNoTracking()
                .Select(StudentCourseEnrollmentDTO.Projection)
                .ToListAsync(ct);
        }

        public async Task<StudentCourseEnrollmentDTO> GetStudentCourseEnrollmentByIDAsync(int ID, CancellationToken ct = default)
        {
            var StudentCourseEnrollment = await _context.StudentCourseEnrollments
                .Where(sce=>sce.StudentCourseEnrollmentId == ID)
                .Select(StudentCourseEnrollmentDTO.Projection)
                .FirstOrDefaultAsync(ct)?? throw AppException.NotFound("StudentCourseEnrollment is not found");
            return StudentCourseEnrollment;
        }

        public async Task<StudentCourseEnrollmentDTO> EntollmentStudentToCourseAsync(
    CreateStudentCourseEnrollmentDTO dto, CancellationToken ct = default)
        {
            var courseOfferingId = dto.CourseOfferingId
                ?? throw AppException.BadRequest("CourseOfferingId is required");
            var enrollmentId = dto.EnrollmentId
                ?? throw AppException.BadRequest("EnrollmentId is required");

            // صف الطالب عبر الشعبة (يعمل كفحص وجود أيضاً)
            var enrollmentClassId = await _context.Enrollments
                .Where(e => e.EnrollmentId == enrollmentId)
                .Select(e => (int?)e.Section.ClassId)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("EnrollmentId is not found");

            // صف المادة عبر ClassCourse
            var offeringClassId = await _context.CourseOfferings
                .Where(o => o.CourseOfferingId == courseOfferingId)
                .Select(o => (int?)o.ClassCourse.ClassId)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("CourseOfferingId is not found");

            if (enrollmentClassId != offeringClassId)
                throw AppException.BadRequest("Cannot enroll the student: the course belongs to a different class");

            var alreadyRegistered = await _context.StudentCourseEnrollments
                .AnyAsync(s => s.CourseOfferingId == courseOfferingId
                            && s.EnrollmentId == enrollmentId, ct);
            if (alreadyRegistered)
                throw AppException.BadRequest("Student is already registered in this course");

            var isEnrollmentCompleted = await _context.Enrollments
                .AnyAsync(e => e.EnrollmentId == enrollmentId
                    && e.Status == (byte)enEnrollmentStatus.Completed
                    && e.RegistrationCompletedAt != null,ct);

            if (!isEnrollmentCompleted)
            {
                throw AppException.BadRequest("This Enrollment is not Complete");
            }

            var entity = new StudentCourseEnrollment
            {
                CourseOfferingId = courseOfferingId,
                EnrollmentId = enrollmentId,
                Status = (byte)enStudentCourseEnrollmentStatus.Registered,
                CreatedByUserId = _current.UserId
            };

            _context.StudentCourseEnrollments.Add(entity);
            await _context.SaveChangesAsync(ct);

            return await GetStudentCourseEnrollmentByIDAsync(entity.StudentCourseEnrollmentId, ct);
        }
        public async Task<StudentCourseEnrollmentDTO> UpdateStudentCourseEnrollmentAsync(int ID,UpdateStudentCourseEnrollmentDTO dto,
            CancellationToken ct = default)
        {
            var StudentCourseEnrollment = await _context.StudentCourseEnrollments
                .FirstOrDefaultAsync(sce => sce.StudentCourseEnrollmentId == ID, ct) ?? throw AppException.NotFound("StudentCourseEnrollment is not found");

            StudentCourseEnrollment.EnrollmentId = dto.EnrollmentId;
            StudentCourseEnrollment.CourseOfferingId = dto.CourseOfferingId;
            StudentCourseEnrollment.Status = dto.Status;

            await _context.SaveChangesAsync(ct);
            return await GetStudentCourseEnrollmentByIDAsync(StudentCourseEnrollment.StudentCourseEnrollmentId,ct);
        }

        public async Task DeleteEnrollmentToCourseAsync(int ID, CancellationToken ct = default)
        {
            var StudentCourseEnrollment = await _context.StudentCourseEnrollments
               .FirstOrDefaultAsync(sce => sce.StudentCourseEnrollmentId == ID, ct) ?? throw AppException.NotFound("StudentCourseEnrollment is not found");

            _context.Remove(StudentCourseEnrollment);
            await _context.SaveChangesAsync(ct);
        }
    }
}
