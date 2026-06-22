using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Keyless]
public partial class DatabankStat
{
    [Column("total")]
    public long? Total { get; set; }

    [Column("not_contacted")]
    public long? NotContacted { get; set; }

    [Column("invited")]
    public long? Invited { get; set; }

    [Column("submitted")]
    public long? Submitted { get; set; }

    [Column("with_revenue")]
    public long? WithRevenue { get; set; }

    [Column("with_investment")]
    public long? WithInvestment { get; set; }
}
