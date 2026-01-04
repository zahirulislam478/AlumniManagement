using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Departments_InstitutionId")]
public partial class Department
{
    [Key]
    public int DepartmentId { get; set; }

    public int InstitutionId { get; set; }

    [StringLength(200)]
    public string DepartmentName { get; set; } = null!;

    [StringLength(50)]
    public string DepartmentCode { get; set; } = null!;

    [StringLength(50)]
    public string? ShortName { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(200)]
    public string? HeadOfDepartment { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Department")]
    public virtual ICollection<Alumnus> Alumni { get; set; } = new List<Alumnus>();

    [InverseProperty("Department")]
    public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();

    [ForeignKey("InstitutionId")]
    [InverseProperty("Departments")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("Department")]
    public virtual ICollection<AcademicProgram> AcademicPrograms { get; set; } = new List<AcademicProgram>();

    [InverseProperty("Department")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
