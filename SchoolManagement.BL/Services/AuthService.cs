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
        public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var username = request.Username.Trim();

            var user = await db.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == username, ct);

            // رسالة واحدة للحالتين حتى لا نكشف وجود اسم المستخدم
            if (user is null || !passwords.Verify(request.Password, user.PasswordHash))
                throw AppException.Unauthorized("اسم المستخدم أو كلمة المرور غير صحيحة.");

            if (!user.IsActive)
                throw AppException.Forbidden("هذا الحساب معطّل.");

            return BuildResponse(user);
        }

        public async Task<LoginResponse> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken ct = default)
        {
            var user = await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId, ct)
                ?? throw AppException.NotFound("المستخدم غير موجود.");

            if (!passwords.Verify(request.CurrentPassword, user.PasswordHash))
                throw AppException.BadRequest("كلمة المرور الحالية غير صحيحة.");

            if (request.CurrentPassword == request.NewPassword)
                throw AppException.BadRequest("كلمة المرور الجديدة يجب أن تختلف عن الحالية.");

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
