using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Table("InstitutionSubscriptionHistory")]
public partial class InstitutionSubscriptionHistory
{
    [Key]
    public int HistoryId { get; set; }

    public int InstitutionId { get; set; }

    public int SubscriptionPlanId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [StringLength(50)]
    public string PaymentStatus { get; set; } = null!;

    [StringLength(50)]
    public string? PaymentMethod { get; set; }

    [StringLength(100)]
    public string? TransactionId { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("InstitutionId")]
    [InverseProperty("InstitutionSubscriptionHistories")]
    public virtual Institution Institution { get; set; } = null!;

    [ForeignKey("SubscriptionPlanId")]
    [InverseProperty("InstitutionSubscriptionHistories")]
    public virtual SubscriptionPlan SubscriptionPlan { get; set; } = null!;
}
