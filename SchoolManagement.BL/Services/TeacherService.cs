using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Common;
using SchoolManagement.BL.DTOs.Teachers;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.BL.Services
{
    //   admin    
    //   cout<<Admin<<endl;

    public interface ITeacherService
    {
        Task<PagedResult<TeacherDto>> GetAllAsync(
            string? search,
            int page,
            int pageSize,
            CancellationToken ct = default);

        Task<TeacherDto> GetByIdAsync(
            int id,
            CancellationToken ct = default);

        Task<TeacherDto> GetByFirstNameAsync(
            string firstName,
            CancellationToken ct = default);
        Task<TeacherDto> CreateAsync(
            CreateTeacherDto request,
            CancellationToken ct = default);

        Task<TeacherDto> UpdateAsync(
            int id,
            UpdateTeacherDto request,
            CancellationToken ct = default);

        Task DeleteAsync(
            int id,
            CancellationToken ct = default);
    }



    public class TeacherService : ITeacherService
    {
        private readonly SchoolDbContext db;

        public TeacherService(SchoolDbContext db)
        {
            this.db = db;
        }

        // GET ALL
        public async Task<PagedResult<TeacherDto>> GetAllAsync(
            string? search,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = db.Teachers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(t =>
                    t.FirstName.Contains(search) ||
                    t.SecondName.Contains(search) ||
                    t.ThirdName.Contains(search) ||
                    t.LastName.Contains(search) ||
                    t.Phone.Contains(search) ||
                    t.Specialization.Contains(search));
            }

            int total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(t => t.TeacherId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(TeacherDto.Projection)
                .ToListAsync(ct);

            return new PagedResult<TeacherDto>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }

        // GET BY ID
        //public async Task<TeacherDto> GetByIdAsync(
        //    int id,
        //    CancellationToken ct = default)
        //{
        //    var teacher = await db.Teachers
        //        .AsNoTracking()
        //        .Where(t => t.TeacherId == id)
        //        .Select(TeacherDto.Projection)
        //        .FirstOrDefaultAsync(ct);

        //    if (teacher == null)
        //        throw AppException.NotFound("Teacher not found.");

        //    return teacher;

        //}

        public async Task<TeacherDto> GetByIdAsync(
    int id,
    CancellationToken ct = default)
        {
            Console.WriteLine($"Requested ID: {id}");

            Console.WriteLine(
                $"Database: {db.Database.GetDbConnection().Database}");

            var totalTeachers = await db.Teachers.CountAsync(ct);

            Console.WriteLine($"Total Teachers: {totalTeachers}");

            var teacherIds = await db.Teachers
                .AsNoTracking()
                .Select(t => t.TeacherId)
                .ToListAsync(ct);

            Console.WriteLine($"Teacher IDs: {string.Join(", ", teacherIds)}");

            // جلب المعلم المطلوب
            var teacher = await db.Teachers
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.TeacherId == id, ct);

            Console.WriteLine(teacher == null
                ? "Teacher is NULL"
                : $"Teacher found: {teacher.TeacherId}");

            if (teacher == null)
                throw AppException.NotFound("Teacher not found.");

            return new TeacherDto
            {
                TeacherId = teacher.TeacherId,
                FirstName = teacher.FirstName,
                SecondName = teacher.SecondName,
                ThirdName = teacher.ThirdName,
                LastName = teacher.LastName,
                Phone = teacher.Phone,
                Address = teacher.Address,
                Specialization = teacher.Specialization,
                Gender = teacher.Gender,
                DateOfBirth = teacher.DateOfBirth,
                HasAccount = teacher.UserId != null
            };
        }

        // GET BY FIRST NAME
        public async Task<TeacherDto> GetByFirstNameAsync(
        string firstName,
        CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw AppException.BadRequest("First name is required.");

            firstName = firstName.Trim();

            var teacher = await db.Teachers
                .AsNoTracking()
                .Where(t => t.FirstName.Contains(firstName))
                .OrderBy(t => t.LastName)
                .Select(TeacherDto.Projection)
                .FirstOrDefaultAsync(ct);

            if (teacher == null)
                throw AppException.NotFound("Teacher not found.");
            return teacher;
        }

        // CREATE
        public async Task<TeacherDto> CreateAsync(
            CreateTeacherDto request,
            CancellationToken ct = default)
        {
            ValidateDateOfBirth(request.DateOfBirth);

            var teacher = new Teacher
            {
                FirstName = request.FirstName.Trim(),
                SecondName = request.SecondName.Trim(),
                ThirdName = request.ThirdName.Trim(),
                LastName = request.LastName.Trim(),
                Phone = request.Phone.Trim(),
                Address = request.Address.Trim(),
                Specialization = request.Specialization.Trim(),
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth,

                // Teacher is created without a login account.
                UserId = null
            };

            //db.Teachers.Add(teacher);

            //await db.SaveChangesAsync(ct);

            try
            {
                db.Teachers.Add(teacher);
                var entityType = db.Model.FindEntityType(typeof(Teacher));

                foreach (var property in entityType!.GetProperties())
                {
                    Console.WriteLine(
                        $"{property.Name} => {property.GetColumnName()}");
                }
                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }

            return await GetByIdAsync(teacher.TeacherId, ct);

        }

        // UPDATE
        public async Task<TeacherDto> UpdateAsync(
            int id,
            UpdateTeacherDto request,
            CancellationToken ct = default)
        {
            ValidateDateOfBirth(request.DateOfBirth);

            var teacher = await db.Teachers
                .FirstOrDefaultAsync(t => t.TeacherId == id, ct);

            if (teacher == null)
                throw AppException.NotFound("Teacher not found.");

            teacher.FirstName = request.FirstName.Trim();
            teacher.SecondName = request.SecondName.Trim();
            teacher.ThirdName = request.ThirdName.Trim();
            teacher.LastName = request.LastName.Trim();
            teacher.Phone = request.Phone.Trim();
            teacher.Address = request.Address.Trim();
            teacher.Specialization = request.Specialization.Trim();
            teacher.Gender = request.Gender;
            teacher.DateOfBirth = request.DateOfBirth;

            // UserId is intentionally not modified.

            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(id, ct);
        }

        // DELETE
        public async Task DeleteAsync(
            int id,
            CancellationToken ct = default)
        {
            var teacher = await db.Teachers
                .FirstOrDefaultAsync(t => t.TeacherId == id, ct);

            if (teacher == null)
                throw AppException.NotFound("Teacher not found.");

            if (teacher.UserId != null)
            {
                throw AppException.Conflict(
                    "Cannot delete a teacher linked to a user account.");
            }

            bool hasAssignments = await db.TeacherCourseAssignments
                .AnyAsync(x => x.TeacherId == id, ct);

            bool hasAttendanceSessions = await db.AttendanceSessions
                .AnyAsync(x => x.TeacherId == id, ct);

            bool hasTeacherAttendance = await db.TeacherAttendances
                .AnyAsync(x => x.TeacherId == id, ct);

            bool isHomeroomTeacher = await db.Classes
                .AnyAsync(x => x.HomeroomTeacherId == id, ct);

            if (hasAssignments ||
                hasAttendanceSessions ||
                hasTeacherAttendance ||
                isHomeroomTeacher)
            {
                throw AppException.Conflict(
                    "Cannot delete this teacher because related records exist.");
            }

            db.Teachers.Remove(teacher);

            await db.SaveChangesAsync(ct);
        }

        // VALIDATION
        private static void ValidateDateOfBirth(DateOnly date)
        {
            if (date == default ||
                date >= DateOnly.FromDateTime(DateTime.Today))
            {
                throw AppException.BadRequest(
                    "Date of birth must be a valid date in the past.");
            }
        }
    }

}
