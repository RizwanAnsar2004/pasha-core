using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

/// <summary>
/// PSEC events — webinars and seminars managed by admins.
/// </summary>
[Table("events")]
[Index("EventDate", Name = "events_event_date_idx", AllDescending = true)]
[Index("Status", Name = "events_status_idx")]
public partial class Event
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("title")]
    public string Title { get; set; } = null!;

    [Column("summary")]
    public string Summary { get; set; } = null!;

    [Column("about")]
    public string About { get; set; } = null!;

    [Column("event_type")]
    public string EventType { get; set; } = null!;

    [Column("status")]
    public string Status { get; set; } = null!;

    [Column("registration_status")]
    public string RegistrationStatus { get; set; } = null!;

    [Column("event_date")]
    public DateOnly EventDate { get; set; }

    [Column("start_time")]
    public string StartTime { get; set; } = null!;

    [Column("end_time")]
    public string EndTime { get; set; } = null!;

    [Column("timezone")]
    public string Timezone { get; set; } = null!;

    [Column("venue")]
    public string Venue { get; set; } = null!;

    [Column("location")]
    public string Location { get; set; } = null!;

    [Column("format")]
    public string Format { get; set; } = null!;

    [Column("organizer")]
    public string Organizer { get; set; } = null!;

    [Column("expected_attendees")]
    public string ExpectedAttendees { get; set; } = null!;

    [Column("capacity")]
    public int? Capacity { get; set; }

    [Column("capacity_note")]
    public string CapacityNote { get; set; } = null!;

    [Column("entry_type")]
    public string EntryType { get; set; } = null!;

    [Column("registration_url")]
    public string? RegistrationUrl { get; set; }

    /// <summary>
    /// Array of {title, subtitle} for Who Should Attend.
    /// </summary>
    [Column("audience_items", TypeName = "jsonb")]
    public string AudienceItems { get; set; } = null!;

    /// <summary>
    /// Array of {time, title, tag} for the agenda.
    /// </summary>
    [Column("agenda_items", TypeName = "jsonb")]
    public string AgendaItems { get; set; } = null!;

    /// <summary>
    /// Array of {name, role, topic} for featured speakers.
    /// </summary>
    [Column("speakers", TypeName = "jsonb")]
    public string Speakers { get; set; } = null!;

    /// <summary>
    /// Array of partner name strings.
    /// </summary>
    [Column("partners", TypeName = "jsonb")]
    public string Partners { get; set; } = null!;

    [Column("author_email")]
    public string? AuthorEmail { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}
