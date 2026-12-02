using System;
using System.Collections.Generic;

namespace SchoolManagement.DAL.Entities;

public partial class Notification
{
    public long NotificationId { get; set; }

    public int RecipientUserId { get; set; }

    public byte Type { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    public bool IsRead { get; set; }

    public DateTime? ReadAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User RecipientUser { get; set; } = null!;
}
