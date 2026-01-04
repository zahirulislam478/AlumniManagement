using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("AlumniId", Name = "IX_EventReg_AlumniId")]
[Index("EventId", Name = "IX_EventReg_EventId")]
public partial class EventRegistration
{
    [Key]
    public int RegistrationId { get; set; }

    public int EventId { get; set; }

    public int? AlumniId { get; set; }

    public int? StudentId { get; set; }

    public int UserId { get; set; }

    [StringLength(50)]
    public string? RegistrationStatus { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? PaymentAmount { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(100)]
    public string? TransactionId { get; set; }

    public int? PlusGuests { get; set; }

    [StringLength(500)]
    public string? SpecialRequirements { get; set; }

    public DateTime RegisteredAt { get; set; }

    public DateTime? AttendedAt { get; set; }

    [ForeignKey("AlumniId")]
    [InverseProperty("EventRegistrations")]
    public virtual Alumnus? Alumni { get; set; }

    [ForeignKey("EventId")]
    [InverseProperty("EventRegistrations")]
    public virtual Event Event { get; set; } = null!;

    [ForeignKey("StudentId")]
    [InverseProperty("EventRegistrations")]
    public virtual Student? Student { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("EventRegistrations")]
    public virtual User User { get; set; } = null!;
}
