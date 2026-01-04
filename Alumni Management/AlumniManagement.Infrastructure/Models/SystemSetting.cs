using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Settings_InstitutionId")]
public partial class SystemSetting
{
    [Key]
    public int SettingId { get; set; }

    public int? InstitutionId { get; set; }

    [StringLength(100)]
    public string SettingKey { get; set; } = null!;

    public string? SettingValue { get; set; }

    [StringLength(50)]
    public string? SettingType { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
