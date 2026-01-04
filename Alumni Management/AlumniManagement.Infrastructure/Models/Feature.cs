using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("FeatureName", Name = "UQ__Features__55ABBB713BE2B4F5", IsUnique = true)]
[Index("FeatureCode", Name = "UQ__Features__75CE315488DF1C24", IsUnique = true)]
public partial class Feature
{
    [Key]
    public int FeatureId { get; set; }

    [StringLength(100)]
    public string FeatureName { get; set; } = null!;

    [StringLength(50)]
    public string FeatureCode { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    [InverseProperty("Feature")]
    public virtual ICollection<InstitutionFeature> InstitutionFeatures { get; set; } = new List<InstitutionFeature>();
}
