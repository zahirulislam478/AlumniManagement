using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Announcements_InstitutionId")]
[Index("PublishedAt", Name = "IX_Announcements_PublishedAt", AllDescending = true)]
public partial class Announcement
{
    [Key]
    public int AnnouncementId { get; set; }

    public int InstitutionId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    [StringLength(50)]
    public string? AnnouncementType { get; set; }

    [StringLength(50)]
    public string? TargetAudience { get; set; }

    [StringLength(500)]
    public string? TargetBatches { get; set; }

    [StringLength(500)]
    public string? TargetDepartments { get; set; }

    [StringLength(20)]
    public string? Priority { get; set; }

    public bool? IsPublished { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("Announcements")]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [ForeignKey("InstitutionId")]
    [InverseProperty("Announcements")]
    public virtual Institution Institution { get; set; } = null!;
}
