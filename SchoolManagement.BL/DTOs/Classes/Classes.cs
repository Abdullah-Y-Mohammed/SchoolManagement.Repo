using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.DTOs.Classes
{

    public class ClassDto
    {
        public byte ClassId { get; set; }

        public byte StageId { get; set; }

        public string ClassName { get; set; } = null!;

        public int? HomeroomTeacherId { get; set; }

        public static Expression<Func<Class, ClassDto>> Projection =>
            c => new ClassDto
            {
                ClassId = c.ClassId,
                StageId = c.StageId,
                ClassName = c.ClassName,
                HomeroomTeacherId = c.HomeroomTeacherId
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
