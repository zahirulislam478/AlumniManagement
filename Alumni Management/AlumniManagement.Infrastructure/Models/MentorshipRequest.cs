using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class MentorshipRequest
{
    [Key]
    public int RequestId { get; set; }

    public int MentorId { get; set; }

    public int? MenteeStudentId { get; set; }

    public int? MenteeAlumniId { get; set; }

    public int MenteeUserId { get; set; }

    [StringLength(1000)]
    public string? RequestMessage { get; set; }

    [StringLength(50)]
    public string? RequestStatus { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? RespondedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    [ForeignKey("MenteeAlumniId")]
    [InverseProperty("MentorshipRequests")]
    public virtual Alumnus? MenteeAlumni { get; set; }

    [ForeignKey("MenteeStudentId")]
    [InverseProperty("MentorshipRequests")]
    public virtual Student? MenteeStudent { get; set; }

    [ForeignKey("MentorId")]
    [InverseProperty("MentorshipRequests")]
    public virtual Mentor Mentor { get; set; } = null!;
}
