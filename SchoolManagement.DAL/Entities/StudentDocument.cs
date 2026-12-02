using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class StudentDocument
{
    public int StudentDocumentId { get; set; }

    public int StudentId { get; set; }

    public byte DocumentTypeId { get; set; }

    public bool IsSubmitted { get; set; }

    public bool IsVerified { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public DateTime? VerifiedAt { get; set; }

    public string? FilePath { get; set; }

    public string? Notes { get; set; }

    public int? CreatedByUserId { get; set; }

    public int? VerifiedByUserId { get; set; }

    public virtual User? CreatedByUser { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;

    public virtual User? VerifiedByUser { get; set; }
}
