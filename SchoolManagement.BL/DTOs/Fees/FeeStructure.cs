using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;


namespace SchoolManagement.BL.DTOs.Fees
{
    public class FeeStructureCreateDto
    {
        [Required, Range(1, byte.MaxValue)]
        public byte? ClassId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int? AcademicYearId { get; set; }

        [Required, Range(0.01, 99999999.99)]
        public decimal? TotalAmount { get; set; }

        [Required, Range(1, 8)]
        public byte? NumberOfInstallments { get; set; }
    }

    public class FeeStructureUpdateDto
    {
        [Required, Range(0.01, 99999999.99)]
        public decimal? TotalAmount { get; set; }

        [Required, Range(1, 8)]
        public byte? NumberOfInstallments { get; set; }
    }

    public class FeeStructureDto
    {
        public int FeeStructureId { get; set; }
        public int AcademicYearId { get; set; }
        public string AcademicYearName { get; set; } = null!;
        public byte ClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public byte NumberOfInstallments { get; set; }
        public int? CreatedByUserId { get; set; }

        public static readonly Expression<Func<FeeStructure, FeeStructureDto>> Projection =
            f => new FeeStructureDto
            {
                FeeStructureId = f.FeeStructureId,
                AcademicYearId = f.AcademicYearId,
                AcademicYearName = f.AcademicYear.Name,   
                ClassId = f.ClassId,
                ClassName = f.Class.ClassName,                
                TotalAmount = f.TotalAmount,
                NumberOfInstallments = f.NumberOfInstallments,
                CreatedByUserId = f.CreatedByUserId
            };
    }
}
