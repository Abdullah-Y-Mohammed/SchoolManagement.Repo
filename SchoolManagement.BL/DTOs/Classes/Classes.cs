using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;


namespace SchoolManagement.BL.DTOs.Classes
{

    public class ClassDto
    {
        public byte ClassId { get; set; }

        public byte StageId { get; set; }

        public string ClassName { get; set; } = null!;

        public int? CreatedByUserId { get; set; }
        public int? HomeroomTeacherId { get; set; }

        public static Expression<Func<Class, ClassDto>> Projection =>
            c => new ClassDto
            {
                ClassId = c.ClassId,
                StageId = c.StageId,
                ClassName = c.ClassName,
                HomeroomTeacherId = c.HomeroomTeacherId,
                CreatedByUserId = c.CreatedByUserId
            };
    }


    public class CreateClassDto
    {
        [Required]
        public byte StageId { get; set; }

        [Required]
        public string ClassName { get; set; } = null!;

        public int? HomeroomTeacherId { get; set; }

    }


    public class UpdateClassDto
    {
        [Required]
        public byte StageId { get; set; }

        [Required]
        public string ClassName { get; set; } = null!;

        public int? HomeroomTeacherId { get; set; }
    }

}
