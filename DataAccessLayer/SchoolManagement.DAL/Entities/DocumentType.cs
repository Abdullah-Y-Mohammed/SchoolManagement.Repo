using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class DocumentType
{
    public byte DocumentTypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<RegistrationDocumentRequirement> RegistrationDocumentRequirements { get; set; } = new List<RegistrationDocumentRequirement>();

    public virtual ICollection<StudentDocument> StudentDocuments { get; set; } = new List<StudentDocument>();
}
