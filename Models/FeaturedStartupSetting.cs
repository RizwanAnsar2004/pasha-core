using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("featured_startup_settings")]
public partial class FeaturedStartupSetting
{
    [Key]
    [Column("id")]
    public bool Id { get; set; }

    [Column("auto_rotate")]
    public bool AutoRotate { get; set; }

    [Column("show_on_homepage")]
    public bool ShowOnHomepage { get; set; }

    [Column("show_on_directory")]
    public bool ShowOnDirectory { get; set; }

    [Column("show_in_search")]
    public bool ShowInSearch { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
