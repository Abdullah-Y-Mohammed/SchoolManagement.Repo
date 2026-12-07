using System.ComponentModel.DataAnnotations;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.DTOs.Academic.AcademicTerms
{
    public class AcademicTermDto
    {
        public int AcademicTermId { get; set; }
        public int AcademicYearId { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public byte TermOrder { get; set; }
        public int ? CreatedByUserId { get; set; }

        public static AcademicTermDto FromEntity(AcademicTerm entity)
        {
            return new AcademicTermDto
            {
                AcademicTermId = entity.AcademicTermId,
                AcademicYearId = entity.AcademicYearId,
                Name = entity.Name,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                TermOrder = entity.TermOrder,
                CreatedByUserId = entity.CreatedByUserId
            };
        }
    }

    public class CreateAcademicTermDto
    {
        [Required]
        public int AcademicYearId { get; set; }

        [Required, StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = null!;

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Range(1, 255)]
        public byte TermOrder { get; set; }
    }

    public class UpdateAcademicTermDto
    {
        [Required, StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = null!;

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Range(1, 255)]
        public byte TermOrder { get; set; }
    }
}
