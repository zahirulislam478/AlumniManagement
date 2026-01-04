using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Programs_InstitutionId")]
[Table("AcademicPrograms")]
public partial class AcademicProgram
{
    public AcademicProgram()
    {
        Alumni = new HashSet<Alumnus>();
        Mentors = new HashSet<Mentor>();
        Students = new HashSet<Student>();
    }

    [Key]
    public int ProgramId { get; set; }

    public int InstitutionId { get; set; }

    public int DepartmentId { get; set; }

    [StringLength(200)]
    public string ProgramName { get; set; } = null!;

    [StringLength(50)]
    public string? ProgramCode { get; set; }

    [StringLength(50)]
    public string? DegreeLevel { get; set; }

    public int? DurationYears { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation properties
    [ForeignKey("DepartmentId")]
    [InverseProperty("AcademicPrograms")]
    public virtual Department Department { get; set; } = null!;

    [ForeignKey("InstitutionId")]
    [InverseProperty("AcademicPrograms")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("AcademicPrograms")]
    public virtual ICollection<Alumnus> Alumni { get; set; }

    [InverseProperty("AcademicPrograms")]
    public virtual ICollection<Mentor> Mentors { get; set; }

    [InverseProperty("AcademicPrograms")]
    public virtual ICollection<Student> Students { get; set; }
}
