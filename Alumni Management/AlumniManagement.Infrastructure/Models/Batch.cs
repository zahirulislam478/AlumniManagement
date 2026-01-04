using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("DepartmentId", Name = "IX_Batches_DepartmentId")]
[Index("InstitutionId", Name = "IX_Batches_InstitutionId")]
public partial class Batch
{
    [Key]
    public int BatchId { get; set; }

    public int InstitutionId { get; set; }

    public int DepartmentId { get; set; }

    [StringLength(100)]
    public string BatchName { get; set; } = null!;

    public int BatchYear { get; set; }

    public int StartYear { get; set; }

    public int? EndYear { get; set; }

    public int? TotalStudents { get; set; }

    public int? TotalAlumni { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Batch")]
    public virtual ICollection<Alumnus> Alumni { get; set; } = new List<Alumnus>();

    [ForeignKey("DepartmentId")]
    [InverseProperty("Batches")]
    public virtual Department Department { get; set; } = null!;

    [ForeignKey("InstitutionId")]
    [InverseProperty("Batches")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("Batch")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
