using SchoolManagement.DAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;


namespace SchoolManagement.BL.DTOs
{

    public sealed class LoginRequest
    {
        [Required, StringLength(40)]
        public string Username { get; init; } = null!;

        [Required, StringLength(100)]
        public string Password { get; init; } = null!;
    }

    public sealed class ChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; init; } = null!;

        [Required, StringLength(100, MinimumLength = 8)]
        public string NewPassword { get; init; } = null!;
    }

    public sealed class LoginResponse
    {
        public string Token { get; init; } = null!;
        public DateTime ExpiresAtUtc { get; init; }
        public UserDto User { get; init; } = null!;
    }

    // ---------------- Users ----------------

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
            ErrorMessage = "اسم المستخدم يقبل حروفاً إنكليزية وأرقاماً و . _ - فقط.")]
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

    // ---------------- Roles ----------------

    public sealed class RoleDto
    {
        public byte RoleId { get; init; }
        public string Name { get; init; } = null!;
        public int UsersCount { get; init; }
    }

    public sealed class RoleRequest
    {
        [Required, StringLength(255)]
        public string Name { get; init; } = null!;
    }

    // ---------------- Common ----------------

    public sealed class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; init; } = [];
        public int Total { get; init; }
        public int Page { get; init; }
        public int PageSize { get; init; }
    }
}
