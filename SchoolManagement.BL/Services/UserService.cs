using SchoolManagement.BL.Common;
using SchoolManagement.BL.Security;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.DTOs.Common;
using SchoolManagement.BL.DTOs.Users;


namespace SchoolManagement.BL.Services
{
    public interface IUserService
    {
        Task<PagedResult<UserDto>> GetAllAsync(string? search, byte? roleId, bool? isActive, int page, int pageSize, CancellationToken ct = default);
        Task<UserDto> GetByIdAsync(int id, CancellationToken ct = default);
        Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
        Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, int currentUserId, CancellationToken ct = default);
        Task ResetPasswordAsync(int id, ResetPasswordRequest request, CancellationToken ct = default);
    }

    public sealed class UserService(SchoolDbContext db, IPasswordService passwords) : IUserService
    {
        public async Task<PagedResult<UserDto>> GetAllAsync(
            string? search, byte? roleId, bool? isActive, int page, int pageSize, CancellationToken ct = default)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = db.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u => u.Username.Contains(term));
            }

            if (roleId is not null)
                query = query.Where(u => u.RoleId == roleId);

            if (isActive is not null)
                query = query.Where(u => u.IsActive == isActive);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderBy(u => u.UserId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(UserDto.Projection)
                .ToListAsync(ct);
            

            return new PagedResult<UserDto> { Items = items, Total = total, Page = page, PageSize = pageSize };
        }

        public async Task<UserDto> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await db.Users
                .AsNoTracking()
                .Where(u => u.UserId == id)
                .Select(UserDto.Projection)
                .FirstOrDefaultAsync(ct)
                ?? throw AppException.NotFound("User not found.");
        }

        public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
        {
            var username = request.Username.Trim();
          
            if (await db.Users.AnyAsync(u => u.Username == username, ct))
                throw AppException.Conflict("Username already exists.");

            var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleId == request.RoleId, ct)
                ?? throw AppException.BadRequest("Role not found.");

            var user = new User
            {
                Username = username,
                PasswordHash = passwords.Hash(request.Password),
                Role = role,
                MustChangePassword = request.MustChangePassword,
                IsActive = true
            };

            db.Users.Add(user);
            await db.SaveChangesAsync(ct);

            return UserDto.From(user);
        }

        public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, int currentUserId, CancellationToken ct = default)
        {
            var user = await db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == id, ct)
                ?? throw AppException.NotFound("User not found.");

            // حماية: المدير لا يقفل حسابه ولا يغيّر دوره بنفسه
            if (id == currentUserId && (!request.IsActive || request.RoleId != user.RoleId))
                throw AppException.BadRequest("You cannot disable your account or change your role.");

            if (request.RoleId != user.RoleId)
            {
                var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleId == request.RoleId, ct)
                    ?? throw AppException.BadRequest("Role not found.");

                user.RoleId = role.RoleId;
                user.Role = role;
            }

            user.IsActive = request.IsActive;
            user.MustChangePassword = request.MustChangePassword;

            await db.SaveChangesAsync(ct);

            return UserDto.From(user);
        }

        public async Task ResetPasswordAsync(int id, ResetPasswordRequest request, CancellationToken ct = default)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.UserId == id, ct)
                ?? throw AppException.NotFound("User not found.");

            user.PasswordHash = passwords.Hash(request.NewPassword);
            user.MustChangePassword = request.MustChangePassword;

            await db.SaveChangesAsync(ct);
        }
    }
}
