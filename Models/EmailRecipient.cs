using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pasha_Core.Models;

// Hand-written (not scaffolded) — mirrors public.email_recipients.
// The mailer job updates status/error/sent_at after each send.
[Table("email_recipients")]
public class EmailRecipient
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("send_id")]
    public Guid SendId { get; set; }

    [Column("to_email")]
    public string ToEmail { get; set; } = "";

    [Column("to_user_id")]
    public Guid? ToUserId { get; set; }

    [Column("status")]
    public string Status { get; set; } = "queued";

    [Column("error")]
    public string? Error { get; set; }

    [Column("sent_at")]
    public DateTime? SentAt { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}
