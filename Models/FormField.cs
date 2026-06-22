using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("form_fields")]
[Index("SectionId", "ParentFieldId", "SortOrder", Name = "form_fields_section_order_idx")]
public partial class FormField
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("section_id")]
    public Guid SectionId { get; set; }

    [Column("parent_field_id")]
    public Guid? ParentFieldId { get; set; }

    [Column("field_key")]
    public string FieldKey { get; set; } = null!;

    [Column("label")]
    public string? Label { get; set; }

    [Column("hint")]
    public string? Hint { get; set; }

    [Column("placeholder")]
    public string? Placeholder { get; set; }

    [Column("input_type")]
    public int InputType { get; set; }

    [Column("required")]
    public bool Required { get; set; }

    [Column("validation", TypeName = "jsonb")]
    public string Validation { get; set; } = null!;

    [Column("options", TypeName = "jsonb")]
    public string? Options { get; set; }

    [Column("options_source")]
    public string? OptionsSource { get; set; }

    [Column("repeatable")]
    public bool Repeatable { get; set; }

    [Column("min_items")]
    public int? MinItems { get; set; }

    [Column("max_items")]
    public int? MaxItems { get; set; }

    [Column("item_label")]
    public string? ItemLabel { get; set; }

    [Column("column_map")]
    public string? ColumnMap { get; set; }

    [Column("visible")]
    public bool Visible { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("conditional", TypeName = "jsonb")]
    public string? Conditional { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("ParentField")]
    public virtual ICollection<FormField> InverseParentField { get; set; } = new List<FormField>();

    [ForeignKey("ParentFieldId")]
    [InverseProperty("InverseParentField")]
    public virtual FormField? ParentField { get; set; }

    [ForeignKey("SectionId")]
    [InverseProperty("FormFields")]
    public virtual FormSection Section { get; set; } = null!;
}
