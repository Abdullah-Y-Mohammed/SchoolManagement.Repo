using Microsoft.AspNetCore.Http;
using SchoolManagement.BL.Enums;
using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.DTOs.EnrollmentDocuments
{
    public class StudentDocumentDto
    {
        public int StudentDocumentId { get; set; }
        public int StudentId { get; set; }
        public byte DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = null!;
        public enStudentDocumentStatus Status { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public bool HasFile { get; set; }
        public string? Notes { get; set; }
        public int? CreatedByUserId { get; set; }


        public static readonly Expression<Func<StudentDocument, StudentDocumentDto>> Projection =
            d => new StudentDocumentDto
            {
                StudentDocumentId = d.StudentDocumentId,
                StudentId = d.StudentId,
                DocumentTypeId = d.DocumentTypeId,
                DocumentTypeName = d.DocumentType.Name,
                Status = (enStudentDocumentStatus)d.Status,
                SubmittedAt = d.SubmittedAt,
                VerifiedAt = d.VerifiedAt,
                HasFile = d.FilePath != null,
                Notes = d.Notes,
                CreatedByUserId = d.CreatedByUserId
            };
    }

    public class StudentDocumentReviewDto : IValidatableObject
    {
        [Required]
        public enStudentDocumentStatus? Status { get; set; }

        [MaxLength(255)]
        public string? Notes { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (Status is not (enStudentDocumentStatus.Verified or enStudentDocumentStatus.Rejected))
                yield return new ValidationResult(
                    "Status must be either Verified or Rejected.", new[] { nameof(Status) });

            if (Status == enStudentDocumentStatus.Rejected && string.IsNullOrWhiteSpace(Notes))
                yield return new ValidationResult(
                    "Reason for rejection is required.", new[] { nameof(Notes) });
        }
    }

    public record StudentDocumentUploadDto(
        byte DocumentTypeId, Stream Content, string FileName, long Length, string? Notes);

    public class StudentDocumentUploadRequest
    {
        [Required, Range(1, byte.MaxValue)]
        public byte? DocumentTypeId { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;

        [MaxLength(255)]
        public string? Notes { get; set; }
    }

    // داخل الـ Controller:
    // await using var stream = request.File.OpenReadStream();
    // var dto = new StudentDocumentUploadDto(request.DocumentTypeId!.Value, stream,
    //     request.File.FileName, request.File.Length, request.Notes);
}
