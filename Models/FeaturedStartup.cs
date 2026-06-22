using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("featured_startups")]
[Index("FeaturedFrom", "FeaturedUntil", Name = "featured_startups_active_idx")]
[Index("DatabankId", Name = "featured_startups_databank_id_key", IsUnique = true)]
public partial class FeaturedStartup
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("databank_id")]
    public Guid DatabankId { get; set; }

    [Column("featured_from")]
    public DateTime FeaturedFrom { get; set; }

    [Column("featured_until")]
    public DateTime FeaturedUntil { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("DatabankId")]
    [InverseProperty("FeaturedStartup")]
    public virtual Databank Databank { get; set; } = null!;
}
