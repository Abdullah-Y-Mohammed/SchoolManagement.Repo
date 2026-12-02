using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class RegistrationDocumentRequirement
{
    public int RequirementId { get; set; }

    public byte DocumentTypeId { get; set; }

    public bool IsRequired { get; set; }

    public byte StageId { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual Stage Stage { get; set; } = null!;
}
