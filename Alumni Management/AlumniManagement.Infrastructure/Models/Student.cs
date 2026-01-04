using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("BatchId", Name = "IX_Students_BatchId")]
[Index("InstitutionId", Name = "IX_Students_InstitutionId")]
[Index("UserId", Name = "IX_Students_UserId")]
public partial class Student
{
    [Key]
    public int StudentId { get; set; }

    public int InstitutionId { get; set; }

    public int UserId { get; set; }

    [StringLength(50)]
    public string StudentIdNumber { get; set; } = null!;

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

    public int? ExpectedGraduationYear { get; set; }

    [StringLength(50)]
    public string? RegistrationStatus { get; set; }

    public bool IsConverted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? CreatedBy { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<Alumnus> Alumni { get; set; } = new List<Alumnus>();

    [ForeignKey("BatchId")]
    [InverseProperty("Students")]
    public virtual Batch Batch { get; set; } = null!;

    [ForeignKey("DepartmentId")]
    [InverseProperty("Students")]
    public virtual Department Department { get; set; } = null!;

    [InverseProperty("Student")]
    public virtual ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    [ForeignKey("InstitutionId")]
    [InverseProperty("Students")]
    public virtual Institution Institution { get; set; } = null!;

    [InverseProperty("ApplicantStudent")]
    public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();

    [InverseProperty("MenteeStudent")]
    public virtual ICollection<MentorshipRequest> MentorshipRequests { get; set; } = new List<MentorshipRequest>();

    [ForeignKey("ProgramId")]
    [InverseProperty("Students")]
    public virtual AcademicProgram AcademicPrograms { get; set; } = null!; 

    [ForeignKey("UserId")]
    [InverseProperty("Students")]
    public virtual User User { get; set; } = null!;
}
