using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class MentorshipProgram
{
    [Key]
    public int ProgramId { get; set; }

    public int InstitutionId { get; set; }

    [StringLength(200)]
    public string ProgramName { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    [ForeignKey("InstitutionId")]
    [InverseProperty("MentorshipPrograms")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("Program")]
    public virtual ICollection<Mentor> Mentors { get; set; } = new List<Mentor>();
}
