using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace SchoolManagement.BL.DTOs.EnrollmentDocuments
{
    public class RegistrationDocumentRequirementDto
    {
        public int RequirementId { get; set; }
        public byte StageId { get; set; }
        public string StageName { get; set; } = null!;
        public byte DocumentTypeId { get; set; }
        public string DocumentTypeName { get; set; } = null!;
        public bool IsRequired { get; set; }

        // للاستعلامات: يترجمه EF Core إلى SQL
        public static Expression<Func<RegistrationDocumentRequirement, RegistrationDocumentRequirementDto>> Projection =>
            r => new RegistrationDocumentRequirementDto
            {
                RequirementId = r.RequirementId,
                StageId = r.StageId,
                StageName = r.Stage.StageName,
                DocumentTypeId = r.DocumentTypeId,
                DocumentTypeName = r.DocumentType.Name,
                IsRequired = r.IsRequired
            };
    }

    public class CreateRegistrationDocumentRequirementDto
    {
        [Range(1, byte.MaxValue)]
        public byte StageId { get; set; }

        [Range(1, byte.MaxValue)]
        public byte DocumentTypeId { get; set; }

        public bool IsRequired { get; set; } = true;
    }

    public class UpdateRegistrationDocumentRequirementDto
    {
        [Range(1, byte.MaxValue)]
        public byte StageId { get; set; }

        [Range(1, byte.MaxValue)]
        public byte DocumentTypeId { get; set; }

        public bool IsRequired { get; set; }
    }
}