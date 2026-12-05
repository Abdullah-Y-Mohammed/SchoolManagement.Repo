using Microsoft.EntityFrameworkCore;
using SchoolManagement.BL.Common;
using SchoolManagement.BL.DTOs.Role;
using SchoolManagement.BL.Security;
using SchoolManagement.DAL.Data;
using SchoolManagement.DAL.Entities;


namespace SchoolManagement.BL.Services
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync(CancellationToken ct = default);
        Task<RoleDto> CreateAsync(RoleRequestDto request, CancellationToken ct = default);
        Task<RoleDto> UpdateAsync(byte id, RoleRequestDto request, CancellationToken ct = default);
        Task DeleteAsync(byte id, CancellationToken ct = default);
    }

    public sealed class RoleService(SchoolDbContext db) : IRoleService
    {
        public Task<List<RoleDto>> GetAllAsync(CancellationToken ct = default) =>
            db.Roles
                .AsNoTracking()
                .OrderBy(r => r.RoleId)
                .Select(r => new RoleDto { RoleId = r.RoleId, Name = r.Name, UsersCount = r.Users.Count })
                .ToListAsync(ct);

        public async Task<RoleDto> CreateAsync(RoleRequestDto request, CancellationToken ct = default)
        {
            var name = request.Name.Trim();

            if (await db.Roles.AnyAsync(r => r.Name == name, ct))
                throw AppException.Conflict("Role name already exists.");

            var role = new Role { Name = name };
            db.Roles.Add(role);
            await db.SaveChangesAsync(ct);

            return new RoleDto { RoleId = role.RoleId, Name = role.Name, UsersCount = 0 };
        }

        public async Task<RoleDto> UpdateAsync(byte id, RoleRequestDto request, CancellationToken ct = default)
        {
            var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleId == id, ct)
                ?? throw AppException.NotFound("Role not found.");

            // Role names are used in [Authorize(Roles = ...)], so we protect the admin role
            if (role.Name == AppRoles.Admin)
                throw AppException.BadRequest("Cannot modify the admin role.");

            var name = request.Name.Trim();

            if (await db.Roles.AnyAsync(r => r.Name == name && r.RoleId != id, ct))
                throw AppException.Conflict("Role name already exists.");

            role.Name = name;
            await db.SaveChangesAsync(ct);

            return new RoleDto
            {
                RoleId = role.RoleId,
                Name = role.Name,
                UsersCount = await db.Users.CountAsync(u => u.RoleId == id, ct)
            };
        }

        public async Task DeleteAsync(byte id, CancellationToken ct = default)
        {
            var role = await db.Roles.FirstOrDefaultAsync(r => r.RoleId == id, ct)
                ?? throw AppException.NotFound("Role not found.");

            if (role.Name == AppRoles.Admin)
                throw AppException.BadRequest("Cannot delete the admin role.");

            if (await db.Users.AnyAsync(u => u.RoleId == id, ct))
                throw AppException.Conflict("Cannot delete a role that is associated with users.");

            db.Roles.Remove(role);
            await db.SaveChangesAsync(ct);
        }
    }
}
