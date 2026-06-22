using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("submissions")]
[Index("CreatedAt", Name = "submissions_created_idx", AllDescending = true)]
[Index("FounderEmail", Name = "submissions_email_idx")]
[Index("PrimarySector", Name = "submissions_sector_idx")]
public partial class Submission
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("founder_name")]
    public string FounderName { get; set; } = null!;

    [Column("founder_mobile")]
    public string FounderMobile { get; set; } = null!;

    [Column("founder_email")]
    public string FounderEmail { get; set; } = null!;

    [Column("founder_linkedin")]
    public string? FounderLinkedin { get; set; }

    [Column("founder_photo_url")]
    public string? FounderPhotoUrl { get; set; }

    [Column("is_pasha_member")]
    public bool? IsPashaMember { get; set; }

    [Column("startup_name")]
    public string StartupName { get; set; } = null!;

    [Column("hq_city")]
    public string? HqCity { get; set; }

    [Column("hq_other")]
    public string? HqOther { get; set; }

    [Column("website")]
    public string? Website { get; set; }

    [Column("year_founded")]
    public string? YearFounded { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("logo_url")]
    public string? LogoUrl { get; set; }

    [Column("total_founders")]
    public int? TotalFounders { get; set; }

    [Column("female_founders")]
    public int? FemaleFounders { get; set; }

    [Column("cofounders_info")]
    public string? CofoundersInfo { get; set; }

    [Column("total_employees")]
    public int? TotalEmployees { get; set; }

    [Column("female_employees")]
    public int? FemaleEmployees { get; set; }

    [Column("fbr_registered")]
    public bool? FbrRegistered { get; set; }

    [Column("secp_registered")]
    public bool? SecpRegistered { get; set; }

    [Column("secp_number")]
    public string? SecpNumber { get; set; }

    [Column("product_launch_date")]
    public string? ProductLaunchDate { get; set; }

    [Column("mvp_status")]
    public string? MvpStatus { get; set; }

    [Column("business_model")]
    public string? BusinessModel { get; set; }

    [Column("revenue_models")]
    public List<string>? RevenueModels { get; set; }

    [Column("primary_sector")]
    public string? PrimarySector { get; set; }

    [Column("secondary_sector")]
    public string? SecondarySector { get; set; }

    [Column("revenue_band")]
    public string? RevenueBand { get; set; }

    [Column("customer_band")]
    public string? CustomerBand { get; set; }

    [Column("jobs_created")]
    public int? JobsCreated { get; set; }

    [Column("raised_funding")]
    public bool? RaisedFunding { get; set; }

    [Column("funding_stage")]
    public string? FundingStage { get; set; }

    [Column("currently_raising")]
    public bool? CurrentlyRaising { get; set; }

    [Column("pitch_deck_url")]
    public string? PitchDeckUrl { get; set; }

    [Column("pitch_video")]
    public string? PitchVideo { get; set; }

    [Column("competition_wins")]
    public string? CompetitionWins { get; set; }

    [Column("incubated_in_nic")]
    public bool? IncubatedInNic { get; set; }

    [Column("nic_name")]
    public string? NicName { get; set; }

    [Column("nic_cohort")]
    public string? NicCohort { get; set; }

    [Column("nic_year")]
    public int? NicYear { get; set; }

    [Column("engagement_interests")]
    public List<string>? EngagementInterests { get; set; }

    [Column("has_patents")]
    public bool? HasPatents { get; set; }

    [Column("patents_count")]
    public int? PatentsCount { get; set; }

    [Column("whatsapp_optin")]
    public bool? WhatsappOptin { get; set; }

    [Column("facebook_optin")]
    public bool? FacebookOptin { get; set; }

    [Column("closing_notes")]
    public string? ClosingNotes { get; set; }

    [Column("vetting_score")]
    public int? VettingScore { get; set; }

    [Column("reviewer_id")]
    public Guid? ReviewerId { get; set; }

    [Column("reviewer_notes")]
    public string? ReviewerNotes { get; set; }

    [Column("reviewed_at")]
    public DateTime? ReviewedAt { get; set; }

    [Column("source_ip")]
    public string? SourceIp { get; set; }

    [Column("user_agent")]
    public string? UserAgent { get; set; }

    [Column("utm_source")]
    public string? UtmSource { get; set; }

    [Column("utm_medium")]
    public string? UtmMedium { get; set; }

    [Column("utm_campaign")]
    public string? UtmCampaign { get; set; }

    [Column("founders", TypeName = "jsonb")]
    public string Founders { get; set; } = null!;

    [Column("company_linkedin")]
    public string? CompanyLinkedin { get; set; }

    [Column("company_x")]
    public string? CompanyX { get; set; }

    [Column("company_instagram")]
    public string? CompanyInstagram { get; set; }

    [Column("company_facebook")]
    public string? CompanyFacebook { get; set; }

    [Column("company_youtube")]
    public string? CompanyYoutube { get; set; }

    [Column("hq_country")]
    public string? HqCountry { get; set; }

    [Column("outside_pakistan")]
    public bool OutsidePakistan { get; set; }

    [Column("awards")]
    public string? Awards { get; set; }

    [Column("certifications")]
    public string? Certifications { get; set; }

    [Column("founder_role")]
    public string? FounderRole { get; set; }

    [Column("tagline")]
    public string? Tagline { get; set; }

    /// <summary>
    /// Values for admin-defined form fields that have no column_map. Keyed by field_key. Mapped/core fields still write to their dedicated columns.
    /// </summary>
    [Column("answers", TypeName = "jsonb")]
    public string Answers { get; set; } = null!;

    /// <summary>
    /// The applicant (auth.users) who submitted this application. Null for rows created before applicant accounts or entered directly by admins.
    /// </summary>
    [Column("user_id")]
    public Guid? UserId { get; set; }

    /// <summary>
    /// Profile completion percentage (spec §12 ladder: 25/50/75/90/100) computed from the application data at submit time.
    /// </summary>
    [Column("completion_score")]
    public int? CompletionScore { get; set; }

    [InverseProperty("Submission")]
    public virtual ICollection<ApplicationDraft> ApplicationDrafts { get; set; } = new List<ApplicationDraft>();

    [InverseProperty("TaggedSubmission")]
    public virtual ICollection<Databank> Databanks { get; set; } = new List<Databank>();
}
