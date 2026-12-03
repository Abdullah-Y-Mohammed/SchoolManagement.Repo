using System.ComponentModel.DataAnnotations;
namespace SchoolManagement.BL.DTOs.Role
{
    public sealed class RoleDto
    {
        public byte RoleId { get; init; }
        public string Name { get; init; } = null!;
        public int UsersCount { get; init; }
    }

    public sealed class RoleRequestDto
    {
        [Required, StringLength(255)]
        public string Name { get; init; } = null!;
    }
}
