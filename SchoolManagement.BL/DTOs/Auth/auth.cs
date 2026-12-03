using SchoolManagement.BL.DTOs.Users;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.BL.DTOs.Auth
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
}
