using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("JobId", Name = "IX_JobApp_JobId")]
public partial class JobApplication
{
    [Key]
    public int ApplicationId { get; set; }

    public int JobId { get; set; }

    public int? ApplicantAlumniId { get; set; }

    public int? ApplicantStudentId { get; set; }

    public int ApplicantUserId { get; set; }

    public string? CoverLetter { get; set; }

    [StringLength(500)]
    public string? ResumeUrl { get; set; }

    [StringLength(50)]
    public string? ApplicationStatus { get; set; }

    public DateTime AppliedAt { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [ForeignKey("ApplicantAlumniId")]
    [InverseProperty("JobApplications")]
    public virtual Alumnus? ApplicantAlumni { get; set; }

    [ForeignKey("ApplicantStudentId")]
    [InverseProperty("JobApplications")]
    public virtual Student? ApplicantStudent { get; set; }

    [ForeignKey("ApplicantUserId")]
    [InverseProperty("JobApplications")]
    public virtual User ApplicantUser { get; set; } = null!;

    [ForeignKey("JobId")]
    [InverseProperty("JobApplications")]
    public virtual JobPosting Job { get; set; } = null!;
}
