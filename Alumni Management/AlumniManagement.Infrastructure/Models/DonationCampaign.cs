using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class DonationCampaign
{
    [Key]
    public int CampaignId { get; set; }

    public int InstitutionId { get; set; }

    [StringLength(200)]
    public string CampaignName { get; set; } = null!;

    public string? Description { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TargetAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? RaisedAmount { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    [StringLength(500)]
    public string? BannerImageUrl { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("DonationCampaigns")]
    public virtual User CreatedByNavigation { get; set; } = null!;

    [InverseProperty("Campaign")]
    public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();

    [ForeignKey("InstitutionId")]
    [InverseProperty("DonationCampaigns")]
    public virtual Institution Institution { get; set; } = null!;
}
