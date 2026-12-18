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

        public async Task<StudentCourseEnrollmentDTO> EntollmentStudentToCourseAsync(CreateStudentCourseEnrollmentDTO dto, CancellationToken ct = default)
        {
            var CourseOfferingId = dto.CourseOfferingId ?? throw AppException.BadRequest("CourseOfferingId is required");
            var EnrollmentId = dto.EnrollmentId ?? throw AppException.BadRequest("EnrollmentId is required");

            var IsCourseOfferingExist = await _context.CourseOfferings.AnyAsync(c => c.CourseOfferingId == CourseOfferingId);
            var IsEnrollmentExist = await _context.Enrollments.AnyAsync(e => e.EnrollmentId == EnrollmentId);

            if(!IsCourseOfferingExist && !IsEnrollmentExist)
            {
                throw AppException.NotFound("EnrollmentId and CourseOfferingId are not found");
            }
            else if (!IsCourseOfferingExist)
            {
                throw AppException.NotFound("CourseOfferingId is not found");
            }
            else if (!IsEnrollmentExist)
            {
                throw AppException.NotFound("IsEnrollmentExist is not found");
            }

            var StudentCourseEnrollment = new StudentCourseEnrollment
            {
                CourseOfferingId = CourseOfferingId,
                EnrollmentId = EnrollmentId,
                CreatedByUserId = _current.UserId
            };

            _context.StudentCourseEnrollments.Add(StudentCourseEnrollment);
            await _context.SaveChangesAsync(ct);

            return await GetStudentCourseEnrollmentByIDAsync(StudentCourseEnrollment.StudentCourseEnrollmentId,ct);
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
