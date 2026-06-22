using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("form_sections")]
[Index("FormKey", "Step", "SortOrder", Name = "form_sections_form_key_idx")]
[Index("Key", Name = "form_sections_key_key", IsUnique = true)]
[Index("Step", "SortOrder", Name = "form_sections_step_order_idx")]
public partial class FormSection
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("key")]
    public string Key { get; set; } = null!;

    [Column("title")]
    public string Title { get; set; } = null!;

    [Column("subtitle")]
    public string? Subtitle { get; set; }

    [Column("step")]
    public int Step { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Which form this section belongs to: &apos;application&apos; (post-login apply form) or &apos;registration&apos; (sign-up). The builder edits each form independently.
    /// </summary>
    [Column("form_key")]
    public string FormKey { get; set; } = null!;

    [InverseProperty("Section")]
    public virtual ICollection<FormField> FormFields { get; set; } = new List<FormField>();
}
