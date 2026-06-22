using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("admin_users")]
public partial class AdminUser
{
    [Key]
    [Column("email")]
    public string Email { get; set; } = null!;

    [Column("added_at")]
    public DateTime AddedAt { get; set; }

    [Column("added_by")]
    public string? AddedBy { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("org")]
    public string Org { get; set; } = null!;
}
