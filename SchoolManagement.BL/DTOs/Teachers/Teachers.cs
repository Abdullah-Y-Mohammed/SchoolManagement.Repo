using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.DTOs.Teachers
{
    public class TeacherDto
    {
        public int TeacherId { get; set; }

        public string FirstName { get; set; } = null!;
        public string SecondName { get; set; } = null!;
        public string ThirdName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string FullName =>
            $"{FirstName} {SecondName} {ThirdName} {LastName}";

        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Specialization { get; set; } = null!;

        public string? Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public bool HasAccount { get; set; }

        public static Expression<Func<Teacher, TeacherDto>> Projection =>
            t => new TeacherDto
            {
                TeacherId = t.TeacherId,
                FirstName = t.FirstName,
                SecondName = t.SecondName,
                ThirdName = t.ThirdName,
                LastName = t.LastName,
                Phone = t.Phone,
                Address = t.Address,
                Specialization = t.Specialization,
                Gender = (t.Gender == 1 ? "Male" : "Female"),
                DateOfBirth = t.DateOfBirth,
                HasAccount = t.UserId != null
            };
    }
    public class CreateTeacherDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string SecondName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string ThirdName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string Address { get; set; } = null!;

        [Required]
        [StringLength(70)]
        public string Specialization { get; set; } = null!;

        public byte Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }
    }


    public class UpdateTeacherDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string SecondName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string ThirdName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string Address { get; set; } = null!;

        [Required]
        [StringLength(70)]
        public string Specialization { get; set; } = null!;

        [Range(1, 2)]
        public byte Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }
    }
    public sealed class CreateTeacherAccountRequest
    {
        [Required]
        public int TeacherId { get; init; }

        [Required, StringLength(40, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z0-9._-]+$",
            ErrorMessage = "Username can only contain letters, numbers, and the characters . _ -.")]
        public string Username { get; init; } = null!;

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; init; } = null!;
    }
}
