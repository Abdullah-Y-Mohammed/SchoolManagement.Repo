using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SchoolManagement.BL.Services;
using SchoolManagement.DAL.Data;
using SchoolManagement.BL.DTOs.Teachers;


class program
{
    static async Task Main(string[] args)
    {

        var connectionString =
     @"Server=.\SQLEXPRESS;Database=SchoolManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<SchoolDbContext>()
            .UseSqlServer(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging()
            .Options;

        try
        {
            using var db = new SchoolDbContext(options);

            // 1. عرض خصائص Teacher التي يتعرف عليها EF Core
            Console.WriteLine("===== TEACHER EF CORE MODEL =====");

            var entityType = db.Model.FindEntityType(typeof(
                SchoolManagement.DAL.Entities.Teacher));

            foreach (var property in entityType!.GetProperties())
            {
                Console.WriteLine(
                    $"{property.Name} => {property.GetColumnName()}");
            }

            // 2. إنشاء TeacherService
            var teacherService = new TeacherService(db);

            // 3. اختبار إنشاء معلم
            Console.WriteLine("\n===== CREATING TEACHER =====");

            var teacher = await teacherService.CreateAsync(
                new CreateTeacherDto
                {
                    FirstName = "Ali",
                    SecondName = "Ahmed",
                    ThirdName = "Hassan",
                    LastName = "Mohammed",
                    Phone = "07700000000",
                    Address = "Baghdad",
                    Specialization = "Math",
                    Gender = 1,
                    DateOfBirth = new DateOnly(1990, 1, 1)
                });

            Console.WriteLine("\nTeacher created successfully!");
            Console.WriteLine($"Teacher ID: {teacher.TeacherId}");
            Console.WriteLine($"Teacher Name: {teacher.FullName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("\n========== ERROR ==========");
            Console.WriteLine(ex.ToString());

            if (ex.InnerException != null)
            {
                Console.WriteLine("\n========== INNER EXCEPTION ==========");
                Console.WriteLine(ex.InnerException.ToString());
            }
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

}