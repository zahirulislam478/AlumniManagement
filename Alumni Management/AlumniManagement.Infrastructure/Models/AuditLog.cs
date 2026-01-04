using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("CreatedAt", Name = "IX_AuditLogs_CreatedAt", AllDescending = true)]
[Index("InstitutionId", Name = "IX_AuditLogs_InstitutionId")]
[Index("UserId", Name = "IX_AuditLogs_UserId")]
public partial class AuditLog
{
    [Key]
    public long LogId { get; set; }

    public int? InstitutionId { get; set; }

    public int? UserId { get; set; }

    [StringLength(100)]
    public string Action { get; set; } = null!;

    [StringLength(100)]
    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }

    [StringLength(500)]
    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; }
}
