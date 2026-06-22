using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

/// <summary>
/// Admin-managed reusable choice lists. A row whose name matches a code list in src/lib/options.ts overrides it at render time.
/// </summary>
[Table("option_lists")]
[Index("Name", Name = "option_lists_name_key", IsUnique = true)]
public partial class OptionList
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("label")]
    public string? Label { get; set; }

    [Column("items", TypeName = "jsonb")]
    public string Items { get; set; } = null!;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
