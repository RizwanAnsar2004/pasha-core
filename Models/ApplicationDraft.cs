using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("application_drafts")]
[Index("UserId", Name = "application_drafts_user_id_key", IsUnique = true)]
[Index("UserId", Name = "application_drafts_user_idx")]
public partial class ApplicationDraft
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("data", TypeName = "jsonb")]
    public string Data { get; set; } = null!;

    [Column("current_step")]
    public int CurrentStep { get; set; }

    [Column("submission_id")]
    public Guid? SubmissionId { get; set; }

    [Column("submitted_at")]
    public DateTime? SubmittedAt { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// When the applicant accepted the terms/privacy/data-usage agreement at registration.
    /// </summary>
    [Column("consent_at")]
    public DateTime? ConsentAt { get; set; }

    [Column("consent_ip")]
    public string? ConsentIp { get; set; }

    [Column("consent_version")]
    public string? ConsentVersion { get; set; }

    [ForeignKey("SubmissionId")]
    [InverseProperty("ApplicationDrafts")]
    public virtual Submission? Submission { get; set; }
}
