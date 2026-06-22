using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Keyless]
public partial class SubmissionStat
{
    [Column("total")]
    public long? Total { get; set; }

    [Column("pending")]
    public long? Pending { get; set; }

    [Column("approved")]
    public long? Approved { get; set; }

    [Column("rejected")]
    public long? Rejected { get; set; }

    [Column("watchlist")]
    public long? Watchlist { get; set; }

    [Column("last_24h")]
    public long? Last24h { get; set; }

    [Column("last_7d")]
    public long? Last7d { get; set; }
}
