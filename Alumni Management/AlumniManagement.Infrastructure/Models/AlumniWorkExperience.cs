using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Table("AlumniWorkExperience")]
[Index("AlumniId", Name = "IX_WorkExp_AlumniId")]
public partial class AlumniWorkExperience
{
    [Key]
    public int WorkExperienceId { get; set; }

    public int AlumniId { get; set; }

    [StringLength(200)]
    public string CompanyName { get; set; } = null!;

    [StringLength(200)]
    public string Designation { get; set; } = null!;

    [StringLength(100)]
    public string? Industry { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool? IsCurrent { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("AlumniId")]
    [InverseProperty("AlumniWorkExperiences")]
    public virtual Alumnus Alumni { get; set; } = null!;
}
