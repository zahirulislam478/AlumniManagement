using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionCode", Name = "UQ__Institut__4D4898490186E562", IsUnique = true)]
public partial class Institution
{
    [Key]
    public int InstitutionId { get; set; }

    [StringLength(200)]
    public string InstitutionName { get; set; } = null!;

    [StringLength(50)]
    public string InstitutionCode { get; set; } = null!;

    [StringLength(50)]
    public string? InstitutionType { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? Website { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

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
    public string? LogoUrl { get; set; }

    public int? EstablishedYear { get; set; }

    public bool IsActive { get; set; }

    public int SubscriptionPlanId { get; set; }

    public DateTime SubscriptionStartDate { get; set; }

    public DateTime SubscriptionEndDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("Institution")]
    public virtual ICollection<Alumnus> Alumni { get; set; } = new List<Alumnus>();

    [InverseProperty("Institution")]
    public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();

    [InverseProperty("Institution")]
    public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();

    [InverseProperty("Institution")]
    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    [InverseProperty("Institution")]
    public virtual ICollection<DonationCampaign> DonationCampaigns { get; set; } = new List<DonationCampaign>();

    [InverseProperty("Institution")]
    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();

    [InverseProperty("Institution")]
    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    [InverseProperty("Institution")]
    public virtual ICollection<InstitutionFeature> InstitutionFeatures { get; set; } = new List<InstitutionFeature>();

    [InverseProperty("Institution")]
    public virtual ICollection<InstitutionSubscriptionHistory> InstitutionSubscriptionHistories { get; set; } = new List<InstitutionSubscriptionHistory>();

    [InverseProperty("Institution")]
    public virtual ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();

    [InverseProperty("Institution")]
    public virtual ICollection<MentorshipProgram> MentorshipPrograms { get; set; } = new List<MentorshipProgram>();

    [InverseProperty("Institution")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [InverseProperty("Institution")]
    public virtual ICollection<AcademicProgram> AcademicPrograms { get; set; } = new List<AcademicProgram>();

    [InverseProperty("Institution")]
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    [ForeignKey("SubscriptionPlanId")]
    [InverseProperty("Institutions")]
    public virtual SubscriptionPlan SubscriptionPlan { get; set; } = null!;

    [InverseProperty("Institution")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
