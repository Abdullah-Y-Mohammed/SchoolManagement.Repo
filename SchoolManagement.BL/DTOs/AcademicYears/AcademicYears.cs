using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.DTOs.AcademicYears
{
    public class AcademicYearDto
    {
        public int AcademicYearId { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedByUserId { get; set; }

        public static AcademicYearDto FromEntity(AcademicYear entity)
        {
            return new AcademicYearDto
            {
                AcademicYearId = entity.AcademicYearId,
                Name = entity.Name,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                IsActive = entity.IsActive,
                CreatedByUserId = entity.CreatedByUserId
            };
        }
    }

    public abstract class AcademicYearSaveDto : IValidatableObject
    {
        [Required(ErrorMessage = "Academic year name is required.")]
        [StringLength(30, ErrorMessage = "Academic year name cannot exceed 30 characters.")]
        public string Name { get; set; } = null!;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate == default)
                yield return new ValidationResult("StartDate is required.", new[] { nameof(StartDate) });

            if (EndDate == default)
                yield return new ValidationResult("EndDate is required.", new[] { nameof(EndDate) });

            if (StartDate != default && EndDate != default && EndDate <= StartDate)
                yield return new ValidationResult("EndDate must be after StartDate.",
                    new[] { nameof(EndDate) });
        }
    }

    public class CreateAcademicYearDto : AcademicYearSaveDto
    {
    }

    public class UpdateAcademicYearDto : AcademicYearSaveDto
    {
    }
}
