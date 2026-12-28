using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using SchoolManagement.DAL.Entities;

namespace SchoolManagement.BL.DTOs.Users
{

    public sealed class UserDto
    {
        public int UserId { get; init; }
        public string Username { get; init; } = null!;
        public byte RoleId { get; init; }
        public string RoleName { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
        public bool IsActive { get; init; }
        public bool MustChangePassword { get; init; }

        // مصدر واحد للتحويل: يُستخدم داخل الاستعلامات (Select) وخارجها (From)
        public static readonly Expression<Func<User, UserDto>> Projection = u => new UserDto
        {
            UserId = u.UserId,
            Username = u.Username,
            RoleId = u.RoleId,
            RoleName = u.Role.Name,
            CreatedAt = u.CreatedAt,
            IsActive = u.IsActive,
            MustChangePassword = u.MustChangePassword
        };

        private static readonly Func<User, UserDto> Compiled = Projection.Compile();

        public static UserDto From(User user) => Compiled(user);
    }

    public sealed class CreateUserRequest
    {
        // العمود varchar وليس nvarchar، لذلك نسمح بالحروف الإنكليزية فقط
        [Required, StringLength(40, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z0-9._-]+$",
            ErrorMessage = "Username can only contain letters, numbers, and the characters . _ -.")]
        public string Username { get; init; } = null!;

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; init; } = null!;

        [Required]
        public byte RoleId { get; init; }

        public bool MustChangePassword { get; init; } = true;
    }

    public sealed class UpdateUserRequest
    {
        [Required]
        public byte RoleId { get; init; }

        public bool IsActive { get; init; } = true;

        public bool MustChangePassword { get; init; }
    }

    public sealed class ResetPasswordRequest
    {
        [Required, StringLength(100, MinimumLength = 8)]
        public string NewPassword { get; init; } = null!;

        public bool MustChangePassword { get; init; } = true;
    }

    public sealed class CreateStudentAccountRequest
    {
        [Required]
        public int StudentId { get; init; }

        [Required, StringLength(40, MinimumLength = 3)]
        [RegularExpression(@"^[A-Za-z0-9._-]+$",
            ErrorMessage = "Username can only contain letters, numbers, and the characters . _ -.")]
        public string Username { get; init; } = null!;

        [Required, StringLength(100, MinimumLength = 8)]
        public string Password { get; init; } = null!;
    }
}
