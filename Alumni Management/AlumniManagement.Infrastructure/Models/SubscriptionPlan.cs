using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("PlanCode", Name = "UQ__Subscrip__DDC8069BC2655CEC", IsUnique = true)]
public partial class SubscriptionPlan
{
    [Key]
    public int PlanId { get; set; }

    [StringLength(100)]
    public string PlanName { get; set; } = null!;

    [StringLength(50)]
    public string PlanCode { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MonthlyPrice { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal YearlyPrice { get; set; }

    public int? MaxAlumni { get; set; }

    public int? MaxStudents { get; set; }

    public int MaxAdmins { get; set; }

    public string? Features { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("SubscriptionPlan")]
    public virtual ICollection<InstitutionSubscriptionHistory> InstitutionSubscriptionHistories { get; set; } = new List<InstitutionSubscriptionHistory>();

    [InverseProperty("SubscriptionPlan")]
    public virtual ICollection<Institution> Institutions { get; set; } = new List<Institution>();
}
