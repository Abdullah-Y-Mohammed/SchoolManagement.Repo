using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using SchoolManagement.DTOs.Students;
using System.Security.Claims;

namespace SchoolManagement.BL.Services
{

    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default);

        Task<StudentDto> GetByIdAsync(int id, CancellationToken ct = default);

        Task<StudentDto> CreateAsync(StudentCreateDto dto, CancellationToken ct = default);

        Task<StudentDto> UpdateAsync(int id, StudentUpdateDto dto, CancellationToken ct = default);

        Task DeleteAsync(int id, CancellationToken ct = default);
    }

    public class StudentService : IStudentService
    {
        private readonly IHttpContextAccessor Accessor;
        private readonly SchoolDbContext _db;

        public StudentService(SchoolDbContext db, IHttpContextAccessor accessor)
        {
            _db = db;
            Accessor = accessor;
        }
        public  async Task<List<StudentDto>> GetAllAsync(CancellationToken ct = default)
        {
            var sudents = await _db.Students
                .AsNoTracking()
                .OrderBy(s => s.StudentId)
                .ToListAsync(ct);
            return sudents.Select(StudentDto.FromEntity).ToList();
        }

        public async Task<StudentDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var student = await _db.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentId == id, ct)?? throw AppException.NotFound("Student is not found");
            return StudentDto.FromEntity(student);
        }

        public async Task<StudentDto> CreateAsync(
            StudentCreateDto dto,CancellationToken ct = default)
        {
            ValidateDateOfBirth(dto.DateOfBirth);


            var userIdClaim = Accessor.HttpContext?
        .User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                throw AppException.BadRequest("Invalid user identity.");
            var student = new Student
            {
                FirstName = dto.FirstName.Trim(),
                SecondName = dto.SecondName.Trim(),
                ThirdName = dto.ThirdName.Trim(),
                LastName = dto.LastName.Trim(),
                DateOfBirth = dto.DateOfBirth,
                Phone = dto.Phone.Trim(),
                Address = dto.Address?.Trim(),
                Gender = dto.Gender,
                CreatedByUserId = userId
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync(ct);
            return StudentDto.FromEntity(student);
        }

        public async Task<StudentDto> UpdateAsync(
            int id, StudentUpdateDto dto, CancellationToken ct = default)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == id, ct);
            if (student is null)
               throw AppException.NotFound("Student is not found");

            ValidateDateOfBirth(dto.DateOfBirth);

            student.FirstName = dto.FirstName.Trim();
            student.SecondName = dto.SecondName.Trim();
            student.ThirdName = dto.ThirdName.Trim();
            student.LastName = dto.LastName.Trim();
            student.DateOfBirth = dto.DateOfBirth;
            student.Phone = dto.Phone.Trim();
            student.Address = dto.Address?.Trim();
            student.Gender = dto.Gender;

            await _db.SaveChangesAsync(ct);

            return StudentDto.FromEntity(student);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var student = await _db.Students.FirstOrDefaultAsync(s => s.StudentId == id, ct);
            if (student is null)
                throw AppException.NotFound("Student is not found");

            var entry = _db.Entry(student);

            var hasRelated =
                await entry.Collection(s => s.Enrollments).Query().AnyAsync(ct) ||
                await entry.Collection(s => s.StudentAttendances).Query().AnyAsync(ct) ||
                await entry.Collection(s => s.StudentDocuments).Query().AnyAsync(ct);

            if (hasRelated)
                throw AppException.Conflict("The student cannot be deleted because there are existing enrollments, attendance records," +
                    " or documents linked to them.");

            _db.Students.Remove(student);
            await _db.SaveChangesAsync(ct);

        }

        private static void ValidateDateOfBirth(DateOnly date)
        {
            if (date >= DateOnly.FromDateTime(DateTime.Today) || date.Year < 1900)
                throw AppException.BadRequest("Date of birth must be a valid date in the past.");
        }

    }
}
