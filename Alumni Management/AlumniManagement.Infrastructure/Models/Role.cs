using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AlumniManagement.Infrastructure.Models;

[Index("NormalizedName", Name = "UQ__Roles__683E5FAE06F29245", IsUnique = true)]
[Index("Name", Name = "UQ__Roles__8A2B616036D0EBEE", IsUnique = true)]
[Table("Roles")]
public partial class Role : IdentityRole<int>
{
    public Role()
    {
        UserRoles = new HashSet<UserRole>();
    }

    [Key]
    [Column("RoleId")]
    public override int Id { get; set; }  // Override Id from IdentityRole

    [StringLength(256)]
    public override string? Name { get; set; }  // Override from IdentityRole

    [StringLength(256)]
    public override string? NormalizedName { get; set; }  // Override from IdentityRole

    [StringLength(500)]
    public string? Description { get; set; }

    public override string? ConcurrencyStamp { get; set; }  // Override from IdentityRole

    // Navigation properties
    [InverseProperty("Role")]
    public virtual ICollection<UserRole> UserRoles { get; set; }
}
