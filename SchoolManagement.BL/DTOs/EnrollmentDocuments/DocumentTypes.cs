using SchoolManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagement.BL.DTOs.EnrollmentDocuments
{
    public class DocumentTypeDto
    {
        public byte DocumentTypeId { get; set; }
        public string Name { get; set; } = null!;

        public static DocumentTypeDto FromEntity(DocumentType d) => new()
        {
            DocumentTypeId = d.DocumentTypeId,
            Name = d.Name
        };
    }

    public class DocumentTypeCreateDto
    {
        [Required, MaxLength(255)]
        public string Name { get; set; } = null!;
    }

    public class DocumentTypeUpdateDto
    {
        [Required, MaxLength(255)]
        public string Name { get; set; } = null!;
    }
}
