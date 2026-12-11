using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.DAL.Data;


namespace SchoolManagement.BL.DTOs.Enrollments
{
    public class EnrollmentCreateDto
    {
        [Required, Range(1, int.MaxValue)] public int? StudentId { get; set; }
        [Required, Range(1, int.MaxValue)] public int? AcademicYearId { get; set; }
        [Required, Range(1, byte.MaxValue)] public byte? SectionId { get; set; }
    }

    public class EnrollmentDto
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int AcademicYearId { get; set; }
        public byte SectionId { get; set; }
        public byte ClassId { get; set; }
        public enEnrollmentStatus Status { get; set; }
        public DateTime RegistrationStartedAt { get; set; }
        public DateTime? RegistrationCompletedAt { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByUsername { get; set; }


        public static Expression<Func<Enrollment, EnrollmentDto>> Projection =>
                e => new EnrollmentDto
                {
                    EnrollmentId = e.EnrollmentId,
                    StudentId = e.StudentId,
                    AcademicYearId = e.AcademicYearId,
                    SectionId = e.SectionId,
                    ClassId = e.Section.ClassId,
                    Status = (enEnrollmentStatus)e.Status,
                    RegistrationStartedAt = e.RegistrationStartedAt,
                    RegistrationCompletedAt = e.RegistrationCompletedAt,
                    CreatedByUserId = e.CreatedByUserId,
                    CreatedByUsername = e.CreatedByUser != null ? e.CreatedByUser.Username : null
                };
    }

    public class EnrollmentDocumentDto
    {
        public int? RequirementId { get; set; }
        public byte DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = null!;
        public bool IsRequired { get; set; }
        public int? StudentDocumentId { get; set; }
        public enStudentDocumentStatus Status { get; set; }   // NotSubmitted إذا لا يوجد مستند
        public DateTime? SubmittedAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public bool HasFile { get; set; }
        public string? Notes { get; set; }
    }

    public class EnrollmentReadinessDto
    {
        public bool CanActivate { get; set; }
        public List<string> MissingDocuments { get; set; } = new();
    }
}
