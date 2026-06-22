using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Pasha_Core.Models;

[Table("databank")]
[Index("City", Name = "databank_city_idx")]
[Index("PrimaryIndustry", Name = "databank_industry_idx")]
[Index("StartupName", Name = "databank_name_idx")]
public partial class Databank
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("source")]
    public string? Source { get; set; }

    [Column("source_id")]
    public string? SourceId { get; set; }

    [Column("startup_name")]
    public string StartupName { get; set; } = null!;

    [Column("company_name")]
    public string? CompanyName { get; set; }

    [Column("tagline")]
    public string? Tagline { get; set; }

    [Column("website")]
    public string? Website { get; set; }

    [Column("founded_date")]
    public DateOnly? FoundedDate { get; set; }

    [Column("primary_industry")]
    public string? PrimaryIndustry { get; set; }

    [Column("secondary_industries")]
    public string? SecondaryIndustries { get; set; }

    [Column("primary_technology")]
    public string? PrimaryTechnology { get; set; }

    [Column("secondary_technologies")]
    public string? SecondaryTechnologies { get; set; }

    [Column("business_types")]
    public string? BusinessTypes { get; set; }

    [Column("product_stage")]
    public string? ProductStage { get; set; }

    [Column("sdgs")]
    public string? Sdgs { get; set; }

    [Column("city")]
    public string? City { get; set; }

    [Column("nic_status")]
    public string? NicStatus { get; set; }

    [Column("nic_name")]
    public string? NicName { get; set; }

    [Column("incubation_stage")]
    public string? IncubationStage { get; set; }

    [Column("cohort")]
    public string? Cohort { get; set; }

    [Column("joining_date")]
    public DateOnly? JoiningDate { get; set; }

    [Column("total_employees")]
    public int? TotalEmployees { get; set; }

    [Column("female_employees")]
    public int? FemaleEmployees { get; set; }

    [Column("current_revenue")]
    public decimal? CurrentRevenue { get; set; }

    [Column("investment_raised")]
    public decimal? InvestmentRaised { get; set; }

    [Column("investment_commitment")]
    public string? InvestmentCommitment { get; set; }

    [Column("investment_raised_from")]
    public string? InvestmentRaisedFrom { get; set; }

    [Column("number_of_customers")]
    public int? NumberOfCustomers { get; set; }

    [Column("jobs_created")]
    public int? JobsCreated { get; set; }

    [Column("contact_person")]
    public string? ContactPerson { get; set; }

    [Column("contact_email")]
    public string? ContactEmail { get; set; }

    [Column("contact_phone")]
    public string? ContactPhone { get; set; }

    [Column("video_pitch")]
    public string? VideoPitch { get; set; }

    [Column("logo_url")]
    public string? LogoUrl { get; set; }

    [Column("pitch_deck_url")]
    public string? PitchDeckUrl { get; set; }

    [Column("startup_idea")]
    public string? StartupIdea { get; set; }

    [Column("business_model")]
    public string? BusinessModel { get; set; }

    [Column("social_impact")]
    public string? SocialImpact { get; set; }

    [Column("secp_verified")]
    public bool? SecpVerified { get; set; }

    [Column("source_status")]
    public string? SourceStatus { get; set; }

    [Column("percent_complete")]
    public int? PercentComplete { get; set; }

    [Column("source_created_at")]
    public DateTime? SourceCreatedAt { get; set; }

    [Column("source_updated_at")]
    public DateTime? SourceUpdatedAt { get; set; }

    [Column("outreach_last_at")]
    public DateTime? OutreachLastAt { get; set; }

    [Column("outreach_notes")]
    public string? OutreachNotes { get; set; }

    [Column("tagged_submission_id")]
    public Guid? TaggedSubmissionId { get; set; }

    [Column("pasha_verified")]
    public bool PashaVerified { get; set; }

    [Column("pasha_verified_at")]
    public DateTime? PashaVerifiedAt { get; set; }

    [Column("pasha_verified_by")]
    public string? PashaVerifiedBy { get; set; }

    [Column("key_persons", TypeName = "jsonb")]
    public string? KeyPersons { get; set; }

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

    [Column("awards")]
    public string? Awards { get; set; }

    [Column("certifications")]
    public string? Certifications { get; set; }

    /// <summary>
    /// Women-led badge — opt-in (spec §9). Set from the submission on approval.
    /// </summary>
    [Column("women_led")]
    public bool? WomenLed { get; set; }

    /// <summary>
    /// Hiring badge — startup is currently hiring. Set from the submission on approval.
    /// </summary>
    [Column("hiring")]
    public bool? Hiring { get; set; }

    /// <summary>
    /// Fundraising badge — startup is currently raising. Set from the submission on approval.
    /// </summary>
    [Column("fundraising")]
    public bool? Fundraising { get; set; }

    /// <summary>
    /// Dynamic application-form field values (field_key → value), mirrored from submissions.answers on approval. Powers the public profile&apos;s richer sections.
    /// </summary>
    [Column("answers", TypeName = "jsonb")]
    public string Answers { get; set; } = null!;

    [InverseProperty("Databank")]
    public virtual FeaturedStartup? FeaturedStartup { get; set; }

    [ForeignKey("TaggedSubmissionId")]
    [InverseProperty("Databanks")]
    public virtual Submission? TaggedSubmission { get; set; }
}
