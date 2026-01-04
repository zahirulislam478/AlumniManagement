using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("BatchId", Name = "IX_Alumni_BatchId")]
[Index("GraduationYear", Name = "IX_Alumni_GraduationYear")]
[Index("InstitutionId", Name = "IX_Alumni_InstitutionId")]
[Index("UserId", Name = "IX_Alumni_UserId")]
public partial class Alumnus
{
    [Key]
    public int AlumniId { get; set; }

    public int InstitutionId { get; set; }

    public int UserId { get; set; }

    public int? StudentId { get; set; }

    [StringLength(50)]
    public string AlumniIdNumber { get; set; } = null!;

    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [StringLength(200)]
    public string? FullNameBangla { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    [StringLength(10)]
    public string? BloodGroup { get; set; }

    [StringLength(50)]
    public string? NationalId { get; set; }

    [StringLength(50)]
    public string? PassportNumber { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(20)]
    public string? AlternatePhone { get; set; }

    [StringLength(500)]
    public string? PresentAddress { get; set; }

    [StringLength(500)]
    public string? PermanentAddress { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    [StringLength(100)]
    public string? Division { get; set; }

    [StringLength(100)]
    public string? Country { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(500)]
    public string? ProfilePictureUrl { get; set; }

    public int DepartmentId { get; set; }

    public int ProgramId { get; set; }

    public int BatchId { get; set; }

    public int AdmissionYear { get; set; }

    public int? GraduationYear { get; set; }

    [Column("CGPA", TypeName = "decimal(4, 2)")]
    public decimal? Cgpa { get; set; }

    [StringLength(200)]
    public string? CurrentCompany { get; set; }

    [StringLength(200)]
    public string? CurrentDesignation { get; set; }

    [StringLength(100)]
    public string? CurrentIndustry { get; set; }

    public int? YearsOfExperience { get; set; }

    [StringLength(200)]
    public string? LinkedIn { get; set; }

    [StringLength(200)]
    public string? Facebook { get; set; }

    [StringLength(200)]
    public string? Twitter { get; set; }

    [StringLength(200)]
    public string? PersonalWebsite { get; set; }

    [StringLength(2000)]
    public string? Bio { get; set; }

    [StringLength(1000)]
    public string? Skills { get; set; }

    public bool? ShowEmail { get; set; }

    public bool? ShowPhone { get; set; }

    public bool? ShowAddress { get; set; }

    public bool? ShowProfessionalInfo { get; set; }

    public bool? IsProfilePublic { get; set; }

    public bool? IsAvailableForMentorship { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    [InverseProperty("Alumni")]
    public virtual ICollection<AlumniAchievement> AlumniAchievements { get; set; } = new List<AlumniAchievement>();

    [InverseProperty("Alumni")]
    public virtual ICollection<AlumniEducation> AlumniEducations { get; set; } = new List<AlumniEducation>();

    [InverseProperty("Alumni")]
    public virtual ICollection<AlumniWorkExperience> AlumniWorkExperiences { get; set; } = new List<AlumniWorkExperience>();

    [ForeignKey("BatchId")]
    [InverseProperty("Alumni")]
    public virtual Batch Batch { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("Alumni")]
    public virtual Department Department { get; set; } = null!;

    [InverseProperty("DonorAlumni")]
    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();

    [InverseProperty("Alumni")]
    public virtual ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    [ForeignKey("InstitutionId")]
    [InverseProperty("Alumni")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("ApplicantAlumni")]
    public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();

    [InverseProperty("PostedByAlumni")]
    public virtual ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();

    [InverseProperty("Alumni")]
    public virtual ICollection<Mentor> Mentors { get; set; } = new List<Mentor>();

    [InverseProperty("MenteeAlumni")]
    public virtual ICollection<MentorshipRequest> MentorshipRequests { get; set; } = new List<MentorshipRequest>();

    [ForeignKey("ProgramId")]
    [InverseProperty("Alumni")]
    public virtual AcademicProgram AcademicPrograms { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("Alumni")]
    public virtual Student? Student { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Alumni")]
    public virtual User User { get; set; } = null!;
}
