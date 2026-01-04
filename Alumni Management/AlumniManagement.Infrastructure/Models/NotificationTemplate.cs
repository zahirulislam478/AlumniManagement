using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class NotificationTemplate
{
    [Key]
    public int TemplateId { get; set; }

    public int? InstitutionId { get; set; }

    [StringLength(100)]
    public string TemplateName { get; set; } = null!;

    [StringLength(50)]
    public string TemplateCode { get; set; } = null!;

    [StringLength(500)]
    public string? SubjectTemplate { get; set; }

    public string? EmailBodyTemplate { get; set; }

    [StringLength(500)]
    public string? SmsBodyTemplate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
