using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SchoolManagement.BL.DTOs.Auth;
using SchoolManagement.BL.Security;
using SchoolManagement.BL.Services;
using SchoolManagement.BL.DTOs.Users;

namespace SchoolManagementAPI.Controllers
{

    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService auth, IUserService users) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
            => await auth.LoginAsync(request, ct);

        /// <summary>يُعيد توكن جديداً بعد تغيير كلمة المرور.</summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<ActionResult<LoginResponse>> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
            => await auth.ChangePasswordAsync(User.GetUserId(), request, ct);

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserDto>> Me(CancellationToken ct)
            => await users.GetByIdAsync(User.GetUserId(), ct);
    }
}
