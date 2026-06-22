using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("committee_activities")]
[Index("CreatedAt", Name = "committee_activities_created_at_idx", AllDescending = true)]
public partial class CommitteeActivity
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = null!;

    [Column("type")]
    public string Type { get; set; } = null!;

    [Column("description")]
    public string Description { get; set; } = null!;

    [Column("status")]
    public string Status { get; set; } = null!;

    [Column("author_email")]
    public string? AuthorEmail { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
