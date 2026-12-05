using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Auth;
using SchoolManagement.BL.DTOs.Users;
using SchoolManagement.BL.Security;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;


namespace SchoolManagement.BL.Services
{

    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task<LoginResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default);
    }

    public sealed class AuthService(
        SchoolDbContext db,
        IPasswordService passwords,
        IJwtTokenService jwt) : IAuthService
    {
        // هاش وهمي يُحسب مرة واحدة، يُستخدم عند عدم وجود المستخدم لتوحيد زمن الرد
        private static string? dummyHash;

        public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var username = request.Username.Trim();

            var user = await db.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username, ct);

            dummyHash ??= passwords.Hash(Guid.NewGuid().ToString());

            var passwordOk = passwords.Verify(request.Password, user?.PasswordHash ?? dummyHash);

            // رسالة واحدة وزمن واحد للحالتين حتى لا نكشف وجود اسم المستخدم
            if (user is null || !passwordOk)
                throw AppException.Unauthorized("Username or password is incorrect.");

            if (!user.IsActive)
                throw AppException.Forbidden("This account is disabled.");

            // ترقية الهاش القديم إلى الإعدادات الحالية
            if (passwords.NeedsRehash(user.PasswordHash))
            {
                var newHash = passwords.Hash(request.Password);

                await db.Users
                    .Where(u => u.UserId == user.UserId)
                    .ExecuteUpdateAsync(s => s.SetProperty(u => u.PasswordHash, newHash), ct);
            }

            return BuildResponse(user);
        }

        public async Task<LoginResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default)
        {
            var user = await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId, ct)
                ?? throw AppException.NotFound("User not found.");

            if (!passwords.Verify(request.CurrentPassword, user.PasswordHash))
                throw AppException.BadRequest("Current password is incorrect.");

            if (request.CurrentPassword == request.NewPassword)
                throw AppException.BadRequest("The new password must be different from the current one.");

            user.PasswordHash = passwords.Hash(request.NewPassword);
            user.MustChangePassword = false;
            await db.SaveChangesAsync(ct);

            // توكن جديد بدون علامة "يجب تغيير كلمة المرور"
            return BuildResponse(user);
        }

        private LoginResponse BuildResponse(User user)
        {
            var (token, expires) = jwt.Create(user);

            return new LoginResponse
            {
                Token = token,
                ExpiresAtUtc = expires,
                User = UserDto.From(user)
            };
        }
    }
}
