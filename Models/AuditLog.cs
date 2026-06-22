using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("audit_log")]
[Index("ActorId", Name = "audit_actor_idx")]
[Index("CreatedAt", Name = "audit_created_idx", AllDescending = true)]
[Index("ResourceType", "ResourceId", Name = "audit_resource_idx")]
public partial class AuditLog
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("actor_id")]
    public Guid? ActorId { get; set; }

    [Column("actor_email")]
    public string? ActorEmail { get; set; }

    [Column("action")]
    public string Action { get; set; } = null!;

    [Column("resource_type")]
    public string? ResourceType { get; set; }

    [Column("resource_id")]
    public Guid? ResourceId { get; set; }

    [Column("payload", TypeName = "jsonb")]
    public string? Payload { get; set; }

    [ForeignKey("ActorId")]
    [InverseProperty("AuditLogs")]
    public virtual Profile? Actor { get; set; }
}
