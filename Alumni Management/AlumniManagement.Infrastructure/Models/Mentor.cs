using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class Mentor
{
    [Key]
    public int MentorId { get; set; }

    public int AlumniId { get; set; }

    public int? ProgramId { get; set; }

    [StringLength(500)]
    public string? Expertise { get; set; }

    public int? MaxMentees { get; set; }

    public int? CurrentMentees { get; set; }

    public bool? IsAvailable { get; set; }

    [StringLength(2000)]
    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("AlumniId")]
    [InverseProperty("Mentors")]
    public virtual Alumnus Alumni { get; set; } = null!;

    [InverseProperty("Mentor")]
    public virtual ICollection<MentorshipRequest> MentorshipRequests { get; set; } = new List<MentorshipRequest>();

    [ForeignKey("ProgramId")]
    [InverseProperty("Mentors")]
    public virtual MentorshipProgram? Program { get; set; }

    [ForeignKey("ProgramId")]
    [InverseProperty("Mentors")]
    public virtual AcademicProgram AcademicPrograms { get; set; }
}
