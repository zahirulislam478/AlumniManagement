using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("CreatedAt", Name = "IX_Notifications_CreatedAt", AllDescending = true)]
[Index("RecipientUserId", Name = "IX_Notifications_UserId")]
public partial class Notification
{
    [Key]
    public int NotificationId { get; set; }

    public int InstitutionId { get; set; }

    public int RecipientUserId { get; set; }

    [StringLength(50)]
    public string? NotificationType { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    public string? Message { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public DateTime? SentAt { get; set; }

    public DateTime? ReadAt { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("InstitutionId")]
    [InverseProperty("Notifications")]
    public virtual Institution Institution { get; set; } = null!;

    [ForeignKey("RecipientUserId")]
    [InverseProperty("Notifications")]
    public virtual User RecipientUser { get; set; } = null!;
}
