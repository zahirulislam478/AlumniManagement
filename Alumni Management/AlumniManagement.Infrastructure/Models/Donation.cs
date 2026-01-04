using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("CampaignId", Name = "IX_Donations_CampaignId")]
[Index("DonatedAt", Name = "IX_Donations_DonatedAt", AllDescending = true)]
[Index("InstitutionId", Name = "IX_Donations_InstitutionId")]
public partial class Donation
{
    [Key]
    public int DonationId { get; set; }

    public int InstitutionId { get; set; }

    public int? CampaignId { get; set; }

    public int? DonorAlumniId { get; set; }

    public int DonorUserId { get; set; }

    [StringLength(200)]
    public string? DonorName { get; set; }

    [StringLength(100)]
    public string? DonorEmail { get; set; }

    [StringLength(20)]
    public string? DonorPhone { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [StringLength(10)]
    public string? Currency { get; set; }

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(100)]
    public string? TransactionId { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    public string? PaymentGatewayResponse { get; set; }

    public bool? IsAnonymous { get; set; }

    [StringLength(1000)]
    public string? Message { get; set; }

    [StringLength(500)]
    public string? ReceiptUrl { get; set; }

    public DateTime DonatedAt { get; set; }

    [ForeignKey("CampaignId")]
    [InverseProperty("Donations")]
    public virtual DonationCampaign? Campaign { get; set; }

    [ForeignKey("DonorAlumniId")]
    [InverseProperty("Donations")]
    public virtual Alumnus? DonorAlumni { get; set; }

    [ForeignKey("DonorUserId")]
    [InverseProperty("Donations")]
    public virtual User DonorUser { get; set; } = null!;

    [ForeignKey("InstitutionId")]
    [InverseProperty("Donations")]
    public virtual Institution Institution { get; set; } = null!;
}
