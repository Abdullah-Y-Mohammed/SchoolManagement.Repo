using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;

namespace SchoolManagement.BL.DTOs.Sections
{
    public class SectionDto
    {
        public byte SectionId { get; set; }
        public string SectionName { get; set; } = null!;
        public byte ClassId { get; set; }
        public int? CreatedByUserId { get; set; }


        public static Expression<Func<Section, SectionDto>> Projection =>
            s => new SectionDto
            {
                SectionId = s.SectionId,
                SectionName = s.SectionName,
                ClassId = s.ClassId,
                CreatedByUserId = s.CreatedByUserId
            };
    }

    public class CreateSectionDto
    {
        [Required]
        public string SectionName { get; set; } = null!;
        [Required]
        public byte ClassId { get; set; }
    }

    public class UpdateSectionDto
    {
        [Required]
        public string SectionName { get; set; } = null!;
        [Required]
        public byte ClassId { get; set; }
    }
}
