using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Users_InstitutionId")]
[Index("NormalizedEmail", Name = "IX_Users_NormalizedEmail", IsUnique = true)]
[Index("NormalizedUserName", Name = "IX_Users_NormalizedUserName", IsUnique = true)]
[Table("Users")]
public partial class User : IdentityUser<int>
{
    public User()
    {
        Alumni = new HashSet<Alumnus>();
        Announcements = new HashSet<Announcement>();
        DonationCampaigns = new HashSet<DonationCampaign>();
        Donations = new HashSet<Donation>();
        EventRegistrations = new HashSet<EventRegistration>();
        Events = new HashSet<Event>();
        JobApplications = new HashSet<JobApplication>();
        JobPostings = new HashSet<JobPosting>();
        Notifications = new HashSet<Notification>();
        Students = new HashSet<Student>();
    }

    public int? InstitutionId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("InstitutionId")]
    [InverseProperty("Users")]
    public virtual Institution? Institution { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Alumnus> Alumni { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<Announcement> Announcements { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<DonationCampaign> DonationCampaigns { get; set; }

    [InverseProperty("DonorUser")]
    public virtual ICollection<Donation> Donations { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<EventRegistration> EventRegistrations { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<Event> Events { get; set; }

    [InverseProperty("ApplicantUser")]
    public virtual ICollection<JobApplication> JobApplications { get; set; }

    [InverseProperty("PostedByUser")]
    public virtual ICollection<JobPosting> JobPostings { get; set; }

    [InverseProperty("RecipientUser")]
    public virtual ICollection<Notification> Notifications { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Student> Students { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserClaim> UserClaims { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserLogin> UserLogins { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserRole> UserRoles { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<UserToken> UserTokens { get; set; }
}
