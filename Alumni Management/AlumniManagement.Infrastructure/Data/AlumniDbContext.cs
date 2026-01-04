using System;
using System.Collections.Generic;
using AlumniManagement.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Data;

public partial class AlumniDbContext : IdentityDbContext<User, Role, int>
{
    public AlumniDbContext()
    {
    }

    public AlumniDbContext(DbContextOptions<AlumniDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public virtual DbSet<AlumniAchievement> AlumniAchievements { get; set; }
    public virtual DbSet<AlumniEducation> AlumniEducations { get; set; }
    public virtual DbSet<AlumniWorkExperience> AlumniWorkExperiences { get; set; }
    public virtual DbSet<Alumnus> Alumni { get; set; }
    public virtual DbSet<Announcement> Announcements { get; set; }
    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public virtual DbSet<Batch> Batches { get; set; }
    public virtual DbSet<Department> Departments { get; set; }
    public virtual DbSet<Donation> Donations { get; set; }
    public virtual DbSet<DonationCampaign> DonationCampaigns { get; set; }
    public virtual DbSet<Event> Events { get; set; }
    public virtual DbSet<EventRegistration> EventRegistrations { get; set; }
    public virtual DbSet<Feature> Features { get; set; }
    public virtual DbSet<Institution> Institutions { get; set; }
    public virtual DbSet<InstitutionFeature> InstitutionFeatures { get; set; }
    public virtual DbSet<InstitutionSubscriptionHistory> InstitutionSubscriptionHistories { get; set; }
    public virtual DbSet<JobApplication> JobApplications { get; set; }
    public virtual DbSet<JobPosting> JobPostings { get; set; }
    public virtual DbSet<Mentor> Mentors { get; set; }
    public virtual DbSet<MentorshipProgram> MentorshipPrograms { get; set; }
    public virtual DbSet<MentorshipRequest> MentorshipRequests { get; set; }
    public virtual DbSet<Notification> Notifications { get; set; }
    public virtual DbSet<NotificationTemplate> NotificationTemplates { get; set; }
    public virtual DbSet<AcademicProgram> AcademicPrograms { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public virtual DbSet<SystemSetting> SystemSettings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=AlumniManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);

            // User table has "Id" column, not "UserId"
            // So we DON'T map it: entity.Property(e => e.Id).HasColumnName("UserId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LockoutEnabled).HasDefaultValue(true);
            entity.Property(e => e.AccessFailedCount).HasDefaultValue(0);
            entity.Property(e => e.EmailConfirmed).HasDefaultValue(false);
            entity.Property(e => e.PhoneNumberConfirmed).HasDefaultValue(false);
            entity.Property(e => e.TwoFactorEnabled).HasDefaultValue(false);

            entity.HasOne(d => d.Institution)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Users_Institutions");
        });

        // Configure Role entity - MAP Name to RoleName column
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("RoleId");
            entity.Property(e => e.Name).HasColumnName("RoleName").HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasColumnName("NormalizedRoleName").HasMaxLength(256);
            entity.Property(e => e.ConcurrencyStamp).HasColumnName("ConcurrencyStamp");
        });

        // Configure UserRole junction table
        modelBuilder.Entity<IdentityUserRole<int>>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasKey(ur => new { ur.UserId, ur.RoleId });
        });

        // Configure UserClaim
        modelBuilder.Entity<IdentityUserClaim<int>>(entity =>
        {
            entity.ToTable("UserClaims");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("UserClaimId");
        });

        // Configure UserLogin
        modelBuilder.Entity<IdentityUserLogin<int>>(entity =>
        {
            entity.ToTable("UserLogins");
            entity.HasKey(ul => new { ul.LoginProvider, ul.ProviderKey });
        });

        // Configure UserToken
        modelBuilder.Entity<IdentityUserToken<int>>(entity =>
        {
            entity.ToTable("UserTokens");
            entity.HasKey(ut => new { ut.UserId, ut.LoginProvider, ut.Name });
        });

        // Configure RoleClaim
        modelBuilder.Entity<IdentityRoleClaim<int>>(entity =>
        {
            entity.ToTable("RoleClaims");
        });

        // Entity configurations
        modelBuilder.Entity<AlumniAchievement>(entity =>
        {
            entity.HasKey(e => e.AchievementId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasOne(d => d.Alumni).WithMany(p => p.AlumniAchievements)
                .HasForeignKey(d => d.AlumniId)
                .HasConstraintName("FK_Achievement_Alumni");
        });

        modelBuilder.Entity<AlumniEducation>(entity =>
        {
            entity.HasKey(e => e.EducationId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.HasOne(d => d.Alumni).WithMany(p => p.AlumniEducations)
                .HasForeignKey(d => d.AlumniId)
                .HasConstraintName("FK_Education_Alumni");
        });

        modelBuilder.Entity<AlumniWorkExperience>(entity =>
        {
            entity.HasKey(e => e.WorkExperienceId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsCurrent).HasDefaultValue(false);
            entity.HasOne(d => d.Alumni).WithMany(p => p.AlumniWorkExperiences)
                .HasForeignKey(d => d.AlumniId)
                .HasConstraintName("FK_WorkExp_Alumni");
        });

        modelBuilder.Entity<Alumnus>(entity =>
        {
            entity.HasKey(e => e.AlumniId);
            entity.Property(e => e.Country).HasDefaultValue("Bangladesh");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsAvailableForMentorship).HasDefaultValue(false);
            entity.Property(e => e.IsProfilePublic).HasDefaultValue(true);
            entity.Property(e => e.ShowAddress).HasDefaultValue(false);
            entity.Property(e => e.ShowEmail).HasDefaultValue(false);
            entity.Property(e => e.ShowPhone).HasDefaultValue(false);
            entity.Property(e => e.ShowProfessionalInfo).HasDefaultValue(true);

            entity.HasOne(d => d.Batch).WithMany(p => p.Alumni)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alumni_Batches");

            entity.HasOne(d => d.Department).WithMany(p => p.Alumni)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alumni_Departments");

            entity.HasOne(d => d.Institution).WithMany(p => p.Alumni)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Alumni_Institutions");

            entity.HasOne(d => d.AcademicPrograms).WithMany(p => p.Alumni)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alumni_Programs");

            entity.HasOne(d => d.Student).WithMany(p => p.Alumni)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_Alumni_Students");

            entity.HasOne(d => d.User).WithMany(p => p.Alumni)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alumni_Users");
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasKey(e => e.AnnouncementId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.Property(e => e.Priority).HasDefaultValue("Normal");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Announcements)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Announcements_CreatedBy");

            entity.HasOne(d => d.Institution).WithMany(p => p.Announcements)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Announcements_Institutions");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<Batch>(entity =>
        {
            entity.HasKey(e => e.BatchId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TotalAlumni).HasDefaultValue(0);
            entity.Property(e => e.TotalStudents).HasDefaultValue(0);

            entity.HasOne(d => d.Department).WithMany(p => p.Batches)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Batches_Departments");

            entity.HasOne(d => d.Institution).WithMany(p => p.Batches)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Batches_Institutions");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Institution).WithMany(p => p.Departments)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Departments_Institutions");
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.HasKey(e => e.DonationId);
            entity.Property(e => e.Currency).HasDefaultValue("BDT");
            entity.Property(e => e.DonatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsAnonymous).HasDefaultValue(false);
            entity.Property(e => e.PaymentStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.Campaign).WithMany(p => p.Donations)
                .HasForeignKey(d => d.CampaignId)
                .HasConstraintName("FK_Donations_Campaigns");

            entity.HasOne(d => d.DonorAlumni).WithMany(p => p.Donations)
                .HasForeignKey(d => d.DonorAlumniId)
                .HasConstraintName("FK_Donations_Alumni");

            entity.HasOne(d => d.DonorUser).WithMany(p => p.Donations)
                .HasForeignKey(d => d.DonorUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Donations_Users");

            entity.HasOne(d => d.Institution).WithMany(p => p.Donations)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Donations_Institutions");
        });

        modelBuilder.Entity<DonationCampaign>(entity =>
        {
            entity.HasKey(e => e.CampaignId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.RaisedAmount).HasDefaultValue(0m);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DonationCampaigns)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Campaigns_CreatedBy");

            entity.HasOne(d => d.Institution).WithMany(p => p.DonationCampaigns)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Campaigns_Institutions");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.EventId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsPaidEvent).HasDefaultValue(false);
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.Property(e => e.IsVirtual).HasDefaultValue(false);
            entity.Property(e => e.RegistrationFee).HasDefaultValue(0m);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Events)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Events_CreatedBy");

            entity.HasOne(d => d.Institution).WithMany(p => p.Events)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Events_Institutions");
        });

        modelBuilder.Entity<EventRegistration>(entity =>
        {
            entity.HasKey(e => e.RegistrationId);
            entity.Property(e => e.PlusGuests).HasDefaultValue(0);
            entity.Property(e => e.RegisteredAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.RegistrationStatus).HasDefaultValue("Registered");

            entity.HasOne(d => d.Alumni).WithMany(p => p.EventRegistrations)
                .HasForeignKey(d => d.AlumniId)
                .HasConstraintName("FK_EventReg_Alumni");

            entity.HasOne(d => d.Event).WithMany(p => p.EventRegistrations)
                .HasForeignKey(d => d.EventId)
                .HasConstraintName("FK_EventReg_Events");

            entity.HasOne(d => d.Student).WithMany(p => p.EventRegistrations)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_EventReg_Students");

            entity.HasOne(d => d.User).WithMany(p => p.EventRegistrations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EventReg_Users");
        });

        modelBuilder.Entity<Feature>(entity =>
        {
            entity.HasKey(e => e.FeatureId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Institution>(entity =>
        {
            entity.HasKey(e => e.InstitutionId);
            entity.Property(e => e.Country).HasDefaultValue("Bangladesh");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.SubscriptionPlan).WithMany(p => p.Institutions)
                .HasForeignKey(d => d.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Institutions_SubscriptionPlans");
        });

        modelBuilder.Entity<InstitutionFeature>(entity =>
        {
            entity.HasKey(e => e.InstitutionFeatureId);
            entity.Property(e => e.EnabledAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsEnabled).HasDefaultValue(true);

            entity.HasOne(d => d.Feature).WithMany(p => p.InstitutionFeatures)
                .HasForeignKey(d => d.FeatureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InstitutionFeatures_Features");

            entity.HasOne(d => d.Institution).WithMany(p => p.InstitutionFeatures)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_InstitutionFeatures_Institutions");
        });

        modelBuilder.Entity<InstitutionSubscriptionHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Institution).WithMany(p => p.InstitutionSubscriptionHistories)
                .HasForeignKey(d => d.InstitutionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubHistory_Institutions");

            entity.HasOne(d => d.SubscriptionPlan).WithMany(p => p.InstitutionSubscriptionHistories)
                .HasForeignKey(d => d.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubHistory_Plans");
        });

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasKey(e => e.ApplicationId);
            entity.Property(e => e.ApplicationStatus).HasDefaultValue("Submitted");
            entity.Property(e => e.AppliedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.ApplicantAlumni).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.ApplicantAlumniId)
                .HasConstraintName("FK_JobApp_Alumni");

            entity.HasOne(d => d.ApplicantStudent).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.ApplicantStudentId)
                .HasConstraintName("FK_JobApp_Students");

            entity.HasOne(d => d.ApplicantUser).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.ApplicantUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobApp_Users");

            entity.HasOne(d => d.Job).WithMany(p => p.JobApplications)
                .HasForeignKey(d => d.JobId)
                .HasConstraintName("FK_JobApp_Jobs");
        });

        modelBuilder.Entity<JobPosting>(entity =>
        {
            entity.HasKey(e => e.JobId);
            entity.Property(e => e.ApplicationCount).HasDefaultValue(0);
            entity.Property(e => e.Country).HasDefaultValue("Bangladesh");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PostedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ViewCount).HasDefaultValue(0);

            entity.HasOne(d => d.Institution).WithMany(p => p.JobPostings)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Jobs_Institutions");

            entity.HasOne(d => d.PostedByAlumni).WithMany(p => p.JobPostings)
                .HasForeignKey(d => d.PostedByAlumniId)
                .HasConstraintName("FK_Jobs_Alumni");

            entity.HasOne(d => d.PostedByUser).WithMany(p => p.JobPostings)
                .HasForeignKey(d => d.PostedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Jobs_Users");
        });

        modelBuilder.Entity<Mentor>(entity =>
        {
            entity.HasKey(e => e.MentorId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.CurrentMentees).HasDefaultValue(0);
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.Property(e => e.MaxMentees).HasDefaultValue(5);

            entity.HasOne(d => d.Alumni).WithMany(p => p.Mentors)
                .HasForeignKey(d => d.AlumniId)
                .HasConstraintName("FK_Mentors_Alumni");

            entity.HasOne(d => d.Program).WithMany(p => p.Mentors)
                .HasForeignKey(d => d.ProgramId)
                .HasConstraintName("FK_Mentors_Program");
        });

        modelBuilder.Entity<MentorshipProgram>(entity =>
        {
            entity.HasKey(e => e.ProgramId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Institution).WithMany(p => p.MentorshipPrograms)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_MentorProgram_Institutions");
        });

        modelBuilder.Entity<MentorshipRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId);
            entity.Property(e => e.RequestStatus).HasDefaultValue("Pending");
            entity.Property(e => e.RequestedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.MenteeAlumni).WithMany(p => p.MentorshipRequests)
                .HasForeignKey(d => d.MenteeAlumniId)
                .HasConstraintName("FK_MentorReq_Alumni");

            entity.HasOne(d => d.MenteeStudent).WithMany(p => p.MentorshipRequests)
                .HasForeignKey(d => d.MenteeStudentId)
                .HasConstraintName("FK_MentorReq_Students");

            entity.HasOne(d => d.Mentor).WithMany(p => p.MentorshipRequests)
                .HasForeignKey(d => d.MentorId)
                .HasConstraintName("FK_MentorReq_Mentors");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Status).HasDefaultValue("Pending");

            entity.HasOne(d => d.Institution).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Notifications_Institutions");

            entity.HasOne(d => d.RecipientUser).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.RecipientUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notifications_Users");
        });

        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(e => e.TemplateId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<AcademicProgram>(entity =>
        {
            entity.ToTable("AcademicPrograms");
            entity.HasKey(e => e.ProgramId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Department).WithMany(p => p.AcademicPrograms)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Programs_Departments");

            entity.HasOne(d => d.Institution).WithMany(p => p.AcademicPrograms)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Programs_Institutions");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId);
            entity.Property(e => e.Country).HasDefaultValue("Bangladesh");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.RegistrationStatus).HasDefaultValue("Pending");

            entity.HasOne(d => d.Batch).WithMany(p => p.Students)
                .HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Batches");

            entity.HasOne(d => d.Department).WithMany(p => p.Students)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Departments");

            entity.HasOne(d => d.Institution).WithMany(p => p.Students)
                .HasForeignKey(d => d.InstitutionId)
                .HasConstraintName("FK_Students_Institutions");

            entity.HasOne(d => d.AcademicPrograms).WithMany(p => p.Students)
                .HasForeignKey(d => d.ProgramId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Programs");

            entity.HasOne(d => d.User).WithMany(p => p.Students)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Students_Users");
        });

        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxAdmins).HasDefaultValue(5);
        });

        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingId);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}