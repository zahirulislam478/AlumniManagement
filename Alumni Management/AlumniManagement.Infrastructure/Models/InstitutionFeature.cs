using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class InstitutionFeature
{
    [Key]
    public int InstitutionFeatureId { get; set; }

    public int InstitutionId { get; set; }

    public int FeatureId { get; set; }

    public bool IsEnabled { get; set; }

    public DateTime EnabledAt { get; set; }

    [ForeignKey("FeatureId")]
    [InverseProperty("InstitutionFeatures")]
    public virtual Feature Feature { get; set; } = null!;

    [ForeignKey("InstitutionId")]
    [InverseProperty("InstitutionFeatures")]
    public virtual Institution Institution { get; set; } = null!;
}
