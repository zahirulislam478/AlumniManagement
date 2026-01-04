using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Table("AlumniEducation")]
[Index("AlumniId", Name = "IX_Education_AlumniId")]
public partial class AlumniEducation
{
    [Key]
    public int EducationId { get; set; }

    public int AlumniId { get; set; }

    [StringLength(200)]
    public string InstitutionName { get; set; } = null!;

    [StringLength(200)]
    public string DegreeTitle { get; set; } = null!;

    [StringLength(200)]
    public string? FieldOfStudy { get; set; }

    public int StartYear { get; set; }

    public int? EndYear { get; set; }

    [Column("CGPA", TypeName = "decimal(4, 2)")]
    public decimal? Cgpa { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("AlumniId")]
    [InverseProperty("AlumniEducations")]
    public virtual Alumnus Alumni { get; set; } = null!;
}
