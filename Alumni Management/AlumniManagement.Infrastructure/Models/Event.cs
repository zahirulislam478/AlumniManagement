using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("InstitutionId", Name = "IX_Events_InstitutionId")]
[Index("StartDateTime", Name = "IX_Events_StartDateTime")]
public partial class Event
{
    [Key]
    public int EventId { get; set; }

    public int InstitutionId { get; set; }

    [StringLength(200)]
    public string EventTitle { get; set; } = null!;

    public string? EventDescription { get; set; }

    [StringLength(50)]
    public string? EventType { get; set; }

    [StringLength(50)]
    public string? EventCategory { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    [StringLength(500)]
    public string? Venue { get; set; }

    [StringLength(500)]
    public string? VenueAddress { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? District { get; set; }

    public bool? IsVirtual { get; set; }

    [StringLength(500)]
    public string? VirtualMeetingLink { get; set; }

    [StringLength(500)]
    public string? BannerImageUrl { get; set; }

    public bool? IsPaidEvent { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? RegistrationFee { get; set; }

    public int? MaxAttendees { get; set; }

    public DateTime? RegistrationDeadline { get; set; }

    [StringLength(500)]
    public string? TargetBatches { get; set; }

    [StringLength(500)]
    public string? TargetDepartments { get; set; }

    public bool? IsPublished { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("Events")]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [InverseProperty("Event")]
    public virtual ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    [ForeignKey("InstitutionId")]
    [InverseProperty("Events")]
    public virtual Institution Institution { get; set; } = null!;
}
