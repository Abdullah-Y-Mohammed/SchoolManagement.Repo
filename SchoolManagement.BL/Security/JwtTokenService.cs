using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SchoolManagement.DAL.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace SchoolManagement.BL.Security
{
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Teacher = "Teacher";
        public const string Student = "Student";
    }

    public sealed class JwtSettings
    {
        public string Key { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int ExpiryMinutes { get; set; } = 60;
    }

    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAtUtc) Create(User user);
    }

    public sealed class JwtTokenService(IOptions<JwtSettings> options) : IJwtTokenService
    {
        private readonly JwtSettings _settings = options.Value;

        /// <remarks>يجب أن يكون user.Role محمّلاً.</remarks>
        public (string Token, DateTime ExpiresAtUtc) Create(User user)
        {
            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role.Name),
            new("role_id", user.RoleId.ToString()),
            new("must_change_password", user.MustChangePassword ? "true" : "false")
        };

            var expires = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);
            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }

    public static class UserClaimsExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal) =>
            int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}
