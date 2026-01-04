using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Jobs_InstitutionId")]
[Index("PostedAt", Name = "IX_Jobs_PostedAt", AllDescending = true)]
public partial class JobPosting
{
    [Key]
    public int JobId { get; set; }

    public int InstitutionId { get; set; }

    public int? PostedByAlumniId { get; set; }

    public int PostedByUserId { get; set; }

    [StringLength(200)]
    public string JobTitle { get; set; } = null!;

    [StringLength(200)]
    public string CompanyName { get; set; } = null!;

    [StringLength(200)]
    public string? CompanyWebsite { get; set; }

    [StringLength(500)]
    public string? CompanyLogo { get; set; }

    public string JobDescription { get; set; } = null!;

    [StringLength(50)]
    public string? JobType { get; set; }

    [StringLength(50)]
    public string? WorkMode { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(100)]
    public string? SalaryRange { get; set; }

    [StringLength(100)]
    public string? ExperienceRequired { get; set; }

    [StringLength(200)]
    public string? EducationRequired { get; set; }

    [StringLength(1000)]
    public string? Skills { get; set; }

    public DateTime? ApplicationDeadline { get; set; }

    [StringLength(100)]
    public string? ApplicationEmail { get; set; }

    [StringLength(500)]
    public string? ApplicationUrl { get; set; }

    public bool? IsActive { get; set; }

    public int? ViewCount { get; set; }

    public int? ApplicationCount { get; set; }

    public DateTime PostedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    [ForeignKey("InstitutionId")]
    [InverseProperty("JobPostings")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("Job")]
    public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();

    [ForeignKey("PostedByAlumniId")]
    [InverseProperty("JobPostings")]
    public virtual Alumnus? PostedByAlumni { get; set; }

    [ForeignKey("PostedByUserId")]
    [InverseProperty("JobPostings")]
    public virtual User PostedByUser { get; set; } = null!;
}
