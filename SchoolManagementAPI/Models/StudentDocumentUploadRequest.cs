using System.ComponentModel.DataAnnotations;

namespace SchoolManagementAPI.Models
{
    public class StudentDocumentUploadRequest
    {
        [Required, Range(1, byte.MaxValue)]
        public byte? DocumentTypeId { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!;

        [MaxLength(255)]
        public string? Notes { get; set; }
    }
}
