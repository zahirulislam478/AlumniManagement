using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

public partial class AlumniAchievement
{
    [Key]
    public int AchievementId { get; set; }

    public int AlumniId { get; set; }

    [StringLength(200)]
    public string Title { get; set; } = null!;

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateOnly? AchievementDate { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("AlumniId")]
    [InverseProperty("AlumniAchievements")]
    public virtual Alumnus Alumni { get; set; } = null!;
}
