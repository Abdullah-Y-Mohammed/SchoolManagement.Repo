using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Stage
{
    public byte StageId { get; set; }

    public string StageName { get; set; } = null!;

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<RegistrationDocumentRequirement> RegistrationDocumentRequirements { get; set; } = new List<RegistrationDocumentRequirement>();
}
