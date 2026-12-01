using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class ActivityLog
{
    public long ActivityLogId { get; set; }

    public int? ActorUserId { get; set; }

    public string? ActorUsername { get; set; }

    public string? ActorRole { get; set; }

    public byte Action { get; set; }

    public string TableName { get; set; } = null!;

    public int RecordId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public string Description { get; set; } = null!;

    public int? OwnerTeacherId { get; set; }

    public DateTime CreatedAt { get; set; }
}
