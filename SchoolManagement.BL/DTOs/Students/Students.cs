using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.DTOs.Students;


public class StudentDto
{
    public int StudentId { get; set; }
    public int? UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string SecondName { get; set; } = null!;
    public string ThirdName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string FullName => $"{FirstName} {SecondName} {ThirdName} {LastName}";
    public DateOnly DateOfBirth { get; set; }
    public string Phone { get; set; } = null!;
    public string? Address { get; set; }
    public byte Gender { get; set; }
    public int? CreatedByUserId { get; set; }
    public bool HasAccount { get; set; }


    public Expression<Func<Student, StudentDto>> Projection =>
        s => new StudentDto
        {
            StudentId = s.StudentId,
            UserId = s.UserId,
            FirstName = s.FirstName,
            SecondName = s.SecondName,
            ThirdName = s.ThirdName,
            LastName = s.LastName,
            DateOfBirth = s.DateOfBirth,
            Phone = s.Phone,
            Address = s.Address,
            Gender = s.Gender,
            CreatedByUserId = s.CreatedByUserId,
            HasAccount = s.UserId != null
        };
}
public class StudentCreateDto
{

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string SecondName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string ThirdName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = null!;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Required, MaxLength(20)]
    public string Phone { get; set; } = null!;

    [MaxLength(255)]
    public string? Address { get; set; }

    [Required]
    public byte Gender { get; set; }
}

public class StudentUpdateDto
{

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string SecondName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string ThirdName { get; set; } = null!;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = null!;

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Required, MaxLength(20)]
    public string Phone { get; set; } = null!;

    [MaxLength(255)]
    public string? Address { get; set; }

    [Required]
    public byte Gender { get; set; }
}


